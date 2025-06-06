using IModule.FDLPT.Common;
using IModule.FDLPT.DBModel;
using IModule.FDLPT.Model;
using IModule.FDLPT.PLC;
using Master.Core.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.ViewModel
{
    public partial class BeltParameterViewModel : ObservableRecipient, IHandle
    {
        [ObservableProperty]
        private BeltParameter _beltParameter;
        private IPLC _plc = IPlatformService.Default.GetSingleton<IPLC>(); 

        public BeltParameterViewModel()
        {
            BeltParameter = SqlSugarHelper.DB.Queryable<BeltParameter>().Single() ?? new BeltParameter();
        }

        public void ReadParameterFromPLC()
        {
            var tag = _plc.GetTagInfoByGroup("Belt").FirstOrDefault();
            var data = ((OPC)_plc).ReadArray<float>(tag.TT).GetValue();
            if (data != null)
            {
                BeltParameter.CV1AOutProductDistance = data[0];
                BeltParameter.CV1AEndPosition = data[1];
                BeltParameter.CV1BOutProductDistance = data[2];
                BeltParameter.CV1BEndPosition = data[3];
                BeltParameter.CV2AOutProductDistance = data[4];
                BeltParameter.CV2AEndPosition = data[5];
                BeltParameter.CV2BOutProductDistance = data[6];
                BeltParameter.CV2BEndPosition = data[7];
                BeltParameter.CV3AOutProductDistance = data[8];
                BeltParameter.CV3AEndPosition = data[9];
                BeltParameter.CV3BOutProductDistance = data[10];
                BeltParameter.CV3BEndPosition = data[11];
                BeltParameter.CV4AOutProductDistance = data[12];
                BeltParameter.CV4AEndPosition = data[13];
                BeltParameter.CV4BOutProductDistance = data[14];
                BeltParameter.CV4BEndPosition = data[15];
                BeltParameter.CVTransSpeed = data[16];
                BeltParameter.CVStopSpeed = data[17];
                BeltParameter.CVTransAcceleration = data[18];
                BeltParameter.CVTransDeceleration = data[19];
            }
        }

        /// <summary>
        /// 保存参数
        /// </summary>
        [RelayCommand]
        public void SaveParam()
        {
            //存入数据库
            SqlSugarHelper.DB.Storageable<BeltParameter>(BeltParameter).ExecuteCommand();

            //写入PLC
            var tag = _plc.GetTagInfoByGroup("Belt").FirstOrDefault();
            float[] datas = new float[tag.ElemenCount];
            datas[0] = (float)BeltParameter.CV1AOutProductDistance;
            datas[1] = (float)BeltParameter.CV1AEndPosition;
            datas[2] = (float)BeltParameter.CV1BOutProductDistance;
            datas[3] = (float)BeltParameter.CV1BEndPosition;
            datas[4] = (float)BeltParameter.CV2AOutProductDistance;
            datas[5] = (float)BeltParameter.CV2AEndPosition;
            datas[6] = (float)BeltParameter.CV2BOutProductDistance;
            datas[7] = (float)BeltParameter.CV2BEndPosition;
            datas[8] = (float)BeltParameter.CV3AOutProductDistance;
            datas[9] = (float)BeltParameter.CV3AEndPosition;
            datas[10] = (float)BeltParameter.CV3BOutProductDistance;
            datas[11] = (float)BeltParameter.CV3BEndPosition;
            datas[12] = (float)BeltParameter.CV4AOutProductDistance;
            datas[13] = (float)BeltParameter.CV4AEndPosition;
            datas[14] = (float)BeltParameter.CV4BOutProductDistance;
            datas[15] = (float)BeltParameter.CV4BEndPosition;
            datas[16] = (float)BeltParameter.CVTransSpeed;
            datas[17] = (float)BeltParameter.CVStopSpeed;
            datas[18] = (float)BeltParameter.CVTransAcceleration;
            datas[19] = (float)BeltParameter.CVTransDeceleration;
            ((OPC)_plc).WriteArray<float>(tag.TT, datas).Check("皮带参数");
        }

        /// <summary>
        /// 退出
        /// </summary>
        [RelayCommand]
        public void Exit()
        {
            HelperWindowModel.GetInstance().HideWindow();
        }

        public void Load()
        {
            ReadParameterFromPLC();
        }

        public void Unload()
        {
            //throw new NotImplementedException();
        }
    }
}
