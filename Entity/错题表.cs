using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.Serialization;
using System.Web.Script.Serialization;
using System.Xml.Serialization;
using NewLife;
using NewLife.Data;
using XCode;
using XCode.Cache;
using XCode.Configuration;
using XCode.DataAccessLayer;

namespace QueContentCheck.Entity;

/// <summary>错题表</summary>
[Serializable]
[DataObject]
[Description("错题表")]
[BindTable("temp_err_que", Description = "错题表", ConnName = "QueDB", DbType = DatabaseType.None)]
public partial class TempErrQue : Entity<TempErrQue>
{
    #region 属性
    private Int32 _QueId;
    /// <summary>试题id</summary>
    [DisplayName("试题id")]
    [Description("试题id")]
    [DataObjectField(true, false, false, 0)]
    [BindColumn("que_id", "试题id", "")]
    public Int32 QueId { get => _QueId; set { if (OnPropertyChanging("QueId", value)) { _QueId = value; OnPropertyChanged("QueId"); } } }
    #endregion

    #region 获取/设置 字段值
    /// <summary>获取/设置 字段值</summary>
    /// <param name="name">字段名</param>
    /// <returns></returns>
    public override Object this[String name]
    {
        get => name switch
        {
            "QueId" => _QueId,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "QueId": _QueId = value.ToInt(); break;
                default: base[name] = value; break;
            }
        }
    }
    #endregion

    #region 字段名
    /// <summary>取得错题表字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>试题id</summary>
        public static readonly Field QueId = Meta.Table.FindByName("QueId");
    }

    /// <summary>取得错题表字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>试题id</summary>
        public const String QueId = "QueId";
    }
    #endregion
}