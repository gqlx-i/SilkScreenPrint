using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using IModule.FDLPT.CustomAttribute;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using SqlSugar;
using System.Diagnostics;
using MasterServices.Reflection;
using System.IO;

namespace IModule.FDLPT.Common
{
    public static class SqlSugarHelper
    {
        /// <summary>
        /// 数据库名称
        /// </summary>
        private static readonly string DBName = System.AppDomain.CurrentDomain.BaseDirectory + "test.db";

        static SqlSugarHelper()
        {
            AutoInitTables();
        }

        

        public static SqlSugarClient DB = new SqlSugarClient(new ConnectionConfig()
        {
            ConnectionString = $"datasource={DBName}",
            DbType = DbType.Sqlite,
            IsAutoCloseConnection = true,
            //ConfigureExternalServices = new ConfigureExternalServices()
            //{
            //    EntityService = (property, column) =>
            //    {
            //        var attributes = property.GetCustomAttributes(true);//get all attributes 

            //        if (attributes.Any(it => it is KeyAttribute))// by attribute set primarykey
            //        {
            //            column.IsPrimarykey = true; //有哪些特性可以看 1.2 特性明细
            //        }
            //        //可以写多个，这边可以断点调试
            //        // if (attributes.Any(it => it is NotMappedAttribute))
            //        //{
            //        //    column.IsIgnore= true; 
            //        //}
            //    },
            //    EntityNameService = (type, entity) =>
            //    {
            //        var attributes = type.GetCustomAttributes(true);
            //        if (attributes.Any(it => it is SugarTableExtendAttribute))
            //        {
            //            var instance = Activator.CreateInstance(type);
            //            foreach(var f in instance.GetFields())
            //            {
            //                EntityColumnInfo info = new EntityColumnInfo();
            //                info.PropertyName = f.Name.Substring(0,1).ToUpper() + f.Name.Substring(1);
            //                entity.Columns.Add(info);
            //            }
            //            //var attr = (attributes.First(it => it is TableAttribute) as TableAttribute);
            //            //entity.DbTableName = attr.Name;
            //        }
            //    }
            //}
        },
            (db) =>
            {
                db.Aop.OnLogExecuting = (sql, pars) =>
                {
                    Debug.WriteLine(sql, pars);
                };
            });

        private static void AutoInitTables()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            var entity = assembly.GetTypes()
                .Where(t => t.IsClass && t.Namespace == "IModule.FDLPT.DBModel")
                .ToArray();

            DB.CodeFirst.SetStringDefaultLength(50).InitTables(entity);
        }
    }
}
