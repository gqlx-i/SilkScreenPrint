using IModule.FDLPT.Common;
using IModule.FDLPT.Log;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core.Module;
using System.Timers;

namespace IModule.FDLPT.ViewModel
{
    public partial class IOViewModel : ObservableRecipient, ILoad
    {
        System.Timers.Timer timer;
        CIP plc;

        private IOStatus _ioStatus;
        public IOStatus IOStatus
        {
            get => _ioStatus;
            set => SetProperty(ref _ioStatus, value);
        }

        public IOViewModel()
        {
            plc = IPlatformService.Default.GetSingleton<IPLCOperation, CIP>();
            timer = new System.Timers.Timer();
            timer.Elapsed += Timer_Elapsed;
            timer.Interval = CommonInfo.RefreshInterval;

            //初始化
            _ioStatus = new IOStatus()
            {
                IOItems =
                [
                    new ()
                    {
                        Name = "系统",
                        Input =
                        [
                            new ("START按钮",false),
                            new ("STOP按钮",false),
                            new ("READY按钮",false),
                            new ("手自动开关",false),
                            new ("前开始按钮",false),
                            new ("前停止按钮",false),
                            new ("后停止按钮",false),
                            new ("CDA检测",false),
                            new ("冷水机报警",false),
                            new ("断路器报警",false),
                            new ("分配器报警1",false),
                            new ("分配器报警2",false),
                            new ("浪涌保护器报警",false),
                            new ("MP1电柜温度报警",false),
                            new ("MP1烟雾报警检测",false),
                            new ("MP2电柜温度报警",false),
                            new ("MP2烟雾报警检测",false)
                        ],
                        Output =
                        [
                            new ("START按钮灯",false),
                            new ("STOP按钮灯",false),
                            new ("READY按钮灯",false),
                            new ("前开始按钮灯",false),
                            new ("前停止按钮灯",false),
                            new ("后停止按钮灯",false),
                            new ("三色灯绿",false),
                            new ("三色灯红",false),
                            new ("三色灯黄",false),
                            new ("三色灯蓝",false),
                            new ("蜂鸣器",false),
                            new ("分配器报警清除",false),
                            new ("断路器报警清除",false),
                            new ("伺服主供电",false)
                        ]
                    },
                    new ()
                    {
                        Name = "安全",
                        Input =
                        [
                            new ("前左急停",false),
                            new ("后左急停",false),
                            new ("面板急停",false),
                            new ("前左门左侧门磁1",false),
                            new ("前左门右侧门磁1",false),
                            new ("前右门左侧门磁1",false),
                            new ("前右门右侧门磁1",false),
                            new ("前门安全光幕",false),
                            new ("后左门左侧门磁1",false),
                            new ("后左门右侧门磁1",false),
                            new ("后右门左侧门磁1",false),
                            new ("后右门右侧门磁1",false),
                            new ("后门安全光幕",false)
                        ],
                        Output =
                        [
                            new ("P1",false)
                        ]
                    },
                    new ()
                    {
                        Name = "进片工位",
                        Input =
                        [
                            new ("CV0A有片",false),
                            new ("CV0B有片",false),
                            new ("CV1A有片",false),
                            new ("CV1B有片",false),
                            new ("CV2A有片",false),
                            new ("CV2B有片",false),
                            new ("CV3A有片",false),
                            new ("CV3B有片",false)
                        ],
                        Output =
                        [
                            new ("平台风刀阀",false)
                        ]
                    },
                    new ()
                    {
                        Name = "出片工位",
                        Input =
                        [
                            new ("CV4A有片",false),
                            new ("CV4B有片",false),
                            new ("CV5A有片",false),
                            new ("CV5B有片",false),
                            new ("CV6A有片",false),
                            new ("CV6B有片",false),
                            new ("CV7A有片",false),
                            new ("CV7B有片",false),
                            new ("CV8A有片",false),
                            new ("CV8B有片",false),
                            new ("CV9A有片",false),
                            new ("CV9B有片",false),
                            new ("CV10A有片",false),
                            new ("CV10B有片",false),
                            new ("出片检测A",false),
                            new ("出片检测B",false)
                        ],
                        Output =
                        [
                            new ("出片顶片气缸",false),
                            new ("AOI相机触发",false),
                            new ("AOI相机光源",false)
                        ]
                    },
                    new ()
                    {
                        Name = "印刷工位",
                        Input =
                        [
                            new ("丝网有无检测",false),
                            new ("丝网升降按钮",false)
                        ],
                        Output =
                        [
                            new ("丝网固定气缸伸出",false),
                            new ("丝网固定气缸缩回",false),
                            new ("刮刀下压气缸",false),
                            new ("丝网升降按钮灯",false)
                        ]
                    },
                    new ()
                    {
                        Name = "纠偏工位",
                        Input =
                        [
                           new ("P1",false),
                           new ("P2",false)
                        ],
                        Output =
                        [
                            new ("相机1触发",false),
                            new ("相机2触发",false),
                            new ("相机3触发",false),
                            new ("相机4触发",false),
                            new ("相机5触发",false),
                            new ("相机6触发",false),
                            new ("相机7触发",false),
                            new ("相机8触发",false),
                            new ("相机9触发",false),
                            new ("相机10触发",false),
                            new ("相机1光源",false),
                            new ("相机2光源",false),
                            new ("相机3光源",false),
                            new ("相机4光源",false),
                            new ("相机5光源",false),
                            new ("相机6光源",false),
                            new ("相机7光源",false),
                            new ("相机8光源",false),
                            new ("相机9光源",false),
                            new ("相机10光源",false),
                            new ("丝网Mark1相机触发",false),
                            new ("丝网Mark2相机触发",false),
                            new ("丝网Mark1相机光源",false),
                            new ("丝网Mark2相机光源",false)
                        ]
                    },
                    new ()
                    {
                        Name = "转台工位",
                        Input =
                        [
                            new ("台面1真空度A",false),
                            new ("台面1真空度B",false),
                            new ("台面2真空度A",false),
                            new ("台面2真空度B",false),
                            new ("台面3真空度A",false),
                            new ("台面3真空度B",false),
                            new ("台面4真空度A",false),
                            new ("台面4真空度B",false),
                            new ("进片激光A",false),
                            new ("进片激光B",false),
                            new ("转台保护",false)

                        ],
                        Output =
                        [
                            new ("台面1A吸真空",false),
                            new ("台面1B吸真空",false),
                            new ("台面2A吸真空",false),
                            new ("台面2B吸真空",false),
                            new ("台面3A吸真空",false),
                            new ("台面3B吸真空",false),
                            new ("台面4A吸真空",false),
                            new ("台面4B吸真空",false),
                            new ("台面1大小气",false),
                            new ("台面2大小气",false),
                            new ("台面3大小气",false),
                            new ("台面4大小气",false),
                            new ("台面1A破真空",false),
                            new ("台面1B破真空",false),
                            new ("台面2A破真空",false),
                            new ("台面2B破真空",false),
                            new ("台面3A破真空",false),
                            new ("台面3B破真空",false),
                            new ("台面4A破真空",false),
                            new ("台面4B破真空",false),
                            new ("台面1光源",false),
                            new ("台面2光源",false),
                            new ("台面3光源",false),
                            new ("台面4光源",false),
                            new ("卷纸吹气阀",false)
                        ]
                    }
                ]
            };
        }

        /// <summary>
        /// 关闭窗口
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            timer.Stop();
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void PreLoad()
        {
            timer.Start();
        }

        private async void Timer_Elapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                //读取IO状态
                List<Task> tasks = [];
                for (int i = 0; i < _ioStatus.IOItems.Count; i++)
                {
                    tasks.Add(plc.ReadStructAsync(PLCLabel.BuildLabel("IO显示.", _ioStatus.IOItems[i].Name), _ioStatus.IOItems[i]));
                }

                await Task.WhenAll(tasks);
            }
            catch (Exception ex)
            {
                LogManager.GetInstance().LogError("读取IO失败{0}", ex.Message);
            }
        }
    }
}
