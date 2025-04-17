using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace IModule.FDLPT.Common
{
    //DisplayName           显示名
    //Required              必填项
    //StringLength          字符串长度
    //Range                 数学范围（小数点）
    //RegularExperssion     正则表达式验证--在线正则表达式
    //Compare               两次比较
    /// <summary>
    /// 数据验证帮助类
    /// </summary>
    public static class ValidatetionHelper
    {
        /// <summary>
        /// 数据验证方法
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static ValidResult IsValid(object value)
        {
            ValidResult result = new ValidResult();
            try
            {
                var validationContext = new ValidationContext(value);
                var results = new List<ValidationResult>();
                var isValid = Validator.TryValidateObject(value, validationContext, results, true);

                if (!isValid)
                {
                    result.IsVaild = false;
                    result.ErrorMembers = new List<ErrorMember>();
                    foreach (var item in results)
                    {
                        result.ErrorMembers.Add(new ErrorMember()
                        {
                            ModuleName = validationContext.DisplayName,
                            ErrorMessage = item.ErrorMessage!,
                            ErrorMemberName = item.MemberNames.FirstOrDefault()!
                        }); ;
                    }
                }
                else
                {
                    result.IsVaild = true;
                }
            }
            catch (Exception ex)
            {
                result.IsVaild = false;
                result.ErrorMembers = new List<ErrorMember>();
                result.ErrorMembers.Add(new ErrorMember()
                {
                    ModuleName = value is null ? "unknown" : value!.ToString()!,
                    ErrorMessage = ex.Message,
                    ErrorMemberName = "Internal error"
                });
            }

            return result;
        }
    }
    /// <summary>
    /// 验证结果类
    /// </summary>
    public class ValidResult
    {
        /// <summary>
        /// 错误列表
        /// </summary>
        public List<ErrorMember> ErrorMembers { get; set; } = new List<ErrorMember>();
        /// <summary>
        /// 验证是否通过
        /// </summary>
        public bool IsVaild { get; set; }
    }
    /// <summary>
    /// 错误信息对象
    /// </summary>
    public class ErrorMember
    {
        /// <summary>
        /// 成员名称的DisplayName特性
        /// </summary>
        public string ModuleName { get; set; } = "unknown";
        /// <summary>
        /// 错误消息
        /// </summary>
        public string ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// 成员名称
        /// </summary>
        public string ErrorMemberName { get; set; } = string.Empty;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            //return $"模块名：{(ModuleName is null ? "unknown" : ModuleName)}{Environment.NewLine}属性名称：{(ErrorMemberName is null ? "unknown" : ErrorMemberName)}{Environment.NewLine}异常消息:{(ErrorMessage is null ? "unknown" : ErrorMessage)}";
            return ErrorMessage is null ? "unknown" : ErrorMessage;
        }
    }
}