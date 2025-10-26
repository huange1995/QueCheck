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

/// <summary>试题表</summary>
[Serializable]
[DataObject]
[Description("试题表")]
[BindTable("tq_que_info", Description = "试题表", ConnName = "QueDB", DbType = DatabaseType.None)]
public partial class QueInfo
{
    #region 属性
    private Int32 _QueId;
    /// <summary>试题id</summary>
    [DisplayName("试题id")]
    [Description("试题id")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("que_id", "试题id", "")]
    public Int32 QueId { get => _QueId; set { if (OnPropertyChanging("QueId", value)) { _QueId = value; OnPropertyChanged("QueId"); } } }

    private Int32 _ParentQueId;
    /// <summary>父试题id</summary>
    [DisplayName("父试题id")]
    [Description("父试题id")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("parent_que_id", "父试题id", "")]
    public Int32 ParentQueId { get => _ParentQueId; set { if (OnPropertyChanging("ParentQueId", value)) { _ParentQueId = value; OnPropertyChanged("ParentQueId"); } } }

    private Int32 _SubjectId;
    /// <summary>学科id</summary>
    [DisplayName("学科id")]
    [Description("学科id")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("subject_id", "学科id", "")]
    public Int32 SubjectId { get => _SubjectId; set { if (OnPropertyChanging("SubjectId", value)) { _SubjectId = value; OnPropertyChanged("SubjectId"); } } }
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
            "ParentQueId" => _ParentQueId,
            "SubjectId" => _SubjectId,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "QueId": _QueId = value.ToInt(); break;
                case "ParentQueId": _ParentQueId = value.ToInt(); break;
                case "SubjectId": _SubjectId = value.ToInt(); break;
                default: base[name] = value; break;
            }
        }
    }
    #endregion

    #region 关联映射
    #endregion

    #region 扩展查询
    /// <summary>根据试题id查找</summary>
    /// <param name="queId">试题id</param>
    /// <returns>实体对象</returns>
    public static QueInfo FindByQueId(Int32 queId)
    {
        if (queId < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.QueId == queId);

        // 单对象缓存
        return Meta.SingleCache[queId];

        //return Find(_.QueId == queId);
    }
    #endregion

    #region 字段名
    /// <summary>取得试题表字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>试题id</summary>
        public static readonly Field QueId = FindByName("QueId");

        /// <summary>父试题id</summary>
        public static readonly Field ParentQueId = FindByName("ParentQueId");

        /// <summary>学科id</summary>
        public static readonly Field SubjectId = FindByName("SubjectId");

        static Field FindByName(String name) => Meta.Table.FindByName(name);
    }

    /// <summary>取得试题表字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>试题id</summary>
        public const String QueId = "QueId";

        /// <summary>父试题id</summary>
        public const String ParentQueId = "ParentQueId";

        /// <summary>学科id</summary>
        public const String SubjectId = "SubjectId";
    }
    #endregion
}
