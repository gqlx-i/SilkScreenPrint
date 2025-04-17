using IModule.FDLPT.Common;
using MasterUtils;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Reflection.PortableExecutable;
using System.Threading.Tasks;

namespace IModule.FDLPT
{
    /// <summary>
    /// 上位机配置
    /// </summary>
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export(typeof(IMasterPretreatment))]
    public class Pretreatment : IMasterPretreatment
    {
        /// <inheritdoc/>
        public RunningMode RunningMode => RunningMode.RunningFirst;//设置上位机运行模式，1.登录优先模式 2.运行优先模式

        private List<MachineConnectInfoBase> machines = GlobalService.CameraParamList.Select(o => new MachineConnectInfoBase()
        {
            Name = o.Name,
            Parameters = new Dictionary<string, string>()
            {
                { "Name", o.Name }
            }
        }).Prepend(new MasterUtils.MachineConnectInfoBase("PLC", new Dictionary<string, string>(){
              { "IP",GlobalService.SystemConfig.IP},
              { "Port",GlobalService.SystemConfig.Port.ToString()}
          })).ToList();

        /// <inheritdoc/>
        public List<MachineConnectInfoBase> MasterMachineList => machines;

        /// <inheritdoc/>
        public bool ShowMasterStatus => true;

        /// <inheritdoc/>
        public string ProjectName => IModule.FDLPT.Assets.Langs.Resource.ProjectName;

        /// <inheritdoc/>
        public Task<bool?> LoginAuthenticationAsync(LoginInfo info)
        {

            return Task.FromResult<bool?>(null);
        }
    }
}