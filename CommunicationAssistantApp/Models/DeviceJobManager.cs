using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using CommunicationAssistantApp.Models.Devices;
using CommunicationAssistantApp.Models.Job;
using IoTClient;

namespace CommunicationAssistantApp.Models
{
    public class DeviceJobManager
    {
        public IDevice Device { get; set; }
        private ChannelWriter<IDeviceJob> Writer { get; set; }
        private ChannelReader<IDeviceJob> Reader { get; set; }
        private Dictionary<int, Task> ReadJobEnqueueTasks { get; set; }
        private CancellationTokenSource RunTokenSource { get; set; }
        private Task runTask;

        public DeviceJobManager(IDevice device)
        {
            this.Device = device;
            var channel = Channel.CreateUnbounded<IDeviceJob>();
            Writer = channel.Writer;
            Reader = channel.Reader;
            ReadJobEnqueueTasks = new();
            RunTokenSource = new();
        }

        public void Start()
        {
            runTask = RunAsync(RunTokenSource.Token);
        }

        public async Task RunAsync(CancellationToken cts)
        {
            //if(Reader.TryRead(out var item))
            //{
            //    if(item.JobType == Enums.DeviceJobType.Read)
            //    {
            //        //AddToLinkList
            //    }
            //    var task = item.ExecuteAsync(Device);
            //}
            //else
            //{
            //    //LinkList.First()''
            //}
            await foreach (var job in Reader.ReadAllAsync(cts))
            {
                await job.ExecuteAsync(this.Device);

                /*switch (job.JobType)
                {
                    case Enums.DeviceJobType.Add:
                        ProcessAddJob(job);
                        break;
                    case Enums.DeviceJobType.Delete:
                        break;
                    case Enums.DeviceJobType.Read:
                        break;
                    case Enums.DeviceJobType.Write:
                        break;
                    case Enums.DeviceJobType.Destory:
                        break;
                }*/
            }
        }

        /// <summary>
        /// 取消读取点位任务
        /// </summary>
        /// <returns></returns>
        public async Task CancelReadEnqueueJobAsync()
        {
            RunTokenSource.Cancel();
            await Task.WhenAll(ReadJobEnqueueTasks.Values);
        }

        public ValueTask EnqueueJobAsync(IDeviceJob job)
        {
            return Writer.WriteAsync(job);
        }

        /// <summary>
        /// 设备添加新的点位
        /// </summary>
        /// <param name="variable"></param>
        /// <returns></returns>
        public async Task<Result> AddVariableAsync(Variable variable)
        {
            var addJob = new AddVariableJob() { Variable = variable };

            addJob.OnExcuteCompleted = () =>
            {
                if (ReadJobEnqueueTasks.ContainsKey(addJob.Variable.ReadInterval))
                {
                    return;
                }
                Task task = new Task(async () =>
                {
                    while (!RunTokenSource.IsCancellationRequested)
                    {
                        await Task.Delay(addJob.Variable.ReadInterval);
                        var readJob = new ReadVariableJob()
                        {
                            ReadInterval = addJob.Variable.ReadInterval
                        };
                        await EnqueueJobAsync(readJob);
                    }
                });
                ReadJobEnqueueTasks.Add(addJob.Variable.ReadInterval, task);
                task.Start();
            };
            await EnqueueJobAsync(addJob);
            return await addJob.JobTask;
        }

        public ValueTask DeleteVariableAsync(Variable variable)
        {
            var deleteJob = new DeleteVariableJob() { Variable = variable };
            return EnqueueJobAsync(deleteJob);
        }

        public async Task<Result> WriteVariableAsync(Variable variable, string value)
        {
            var writeJob = new WriteVariableJob() { Variable = variable, Value = value };
            await EnqueueJobAsync(writeJob);
            return await writeJob.JobTask;
        }

        public async Task<Result> ReadVariableOneTimeAsync(Variable variable)
        {
            var readJob = new ReadVariableOneTimeJob() { Variable = variable };
            await EnqueueJobAsync(readJob);
            return await readJob.JobTask;
        }

        public async Task DestoryDevice()
        {
            RunTokenSource.Cancel();
            await Task.WhenAll(ReadJobEnqueueTasks.Values);
            await runTask;
        }
    }
}
