using IModule.FDLPT.DBModel;
using Master.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IModule.FDLPT.MotionControl
{
    public interface IMotionController
    {
        Task<OperateResult> EnableAsync(int axisId);
        Task<OperateResult> DisableAsync(int axisId);
        Task<OperateResult> HomeAsync(int axisId);
        Task<OperateResult> ResetAsync(int axisId);
        Task<OperateResult> StopAsync(int axisId);

        Task<OperateResult<bool> >GetIsEnabledAsync(int axisId);
        Task<OperateResult<bool> >GetIsHomedAsync(int axisId);
        Task<OperateResult<bool>> GetPosLimitStatusAsync(int axisId);
        Task<OperateResult<bool>> GetNegLimitStatusAsync(int axisId);
        Task<OperateResult<float>> GetCurrentPositionAsync(int axisId);
        Task<OperateResult<float>> GetCururentSpeedAsync(int axisId);

        Task<OperateResult> SetSpeedAsync(int axisId, float speed);
        Task<OperateResult> SetPositionAsync(int axisId, float position);
        Task<OperateResult> JogPositiveAsync(int axisId, bool status);
        Task<OperateResult> JogNegativeAsync(int axisId, bool status);
        Task<OperateResult> AbsoluteMoveAsync(int axisId, float position, float speed, bool wait = true, int timeOut = 1000 * 10);
        Task<OperateResult> RelativeMoveAsync(int axisId, float position, float speed, bool wait = true, int timeOut = 1000 * 10);
        Task<OperateResult<bool>> IsInPositionAsync(int axisId, float position, float tolerance = 0.01f);
        Task<OperateResult<bool>> WaitForMoveAsync(int axisId, float position, int timeout = 10000);
        Task<OperateResult> UpdateAxisStatusAsync(Axis axis);
    }
}
