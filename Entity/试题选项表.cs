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

/// <summary>试题选项表</summary>
[Serializable]
[DataObject]
[Description("试题选项表")]
[BindIndex("IU_tq_que_option_que_id_option_id", true, "que_id,option_id")]
[BindTable("tq_que_option", Description = "试题选项表", ConnName = "QueDB", DbType = DatabaseType.None)]
public partial class QueOption
{
    #region 属性
    private Int32 _RecordId;
    /// <summary>记录号</summary>
    [DisplayName("记录号")]
    [Description("记录号")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("RecordId", "记录号", "")]
    public Int32 RecordId { get => _RecordId; set { if (OnPropertyChanging("RecordId", value)) { _RecordId = value; OnPropertyChanged("RecordId"); } } }

    private Int32 _QueId;
    /// <summary>试题id</summary>
    [DisplayName("试题id")]
    [Description("试题id")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("que_id", "试题id", "")]
    public Int32 QueId { get => _QueId; set { if (OnPropertyChanging("QueId", value)) { _QueId = value; OnPropertyChanged("QueId"); } } }

    private String _OptionId;
    /// <summary>选项id</summary>
    [DisplayName("选项id")]
    [Description("选项id")]
    [DataObjectField(false, false, true, 10)]
    [BindColumn("option_id", "选项id", "")]
    public String OptionId { get => _OptionId; set { if (OnPropertyChanging("OptionId", value)) { _OptionId = value; OnPropertyChanged("OptionId"); } } }

    private String _OptionContent;
    /// <summary>选项内容</summary>
    [DisplayName("选项内容")]
    [Description("选项内容")]
    [DataObjectField(false, false, true, 65535)]
    [BindColumn("option_content", "选项内容", "")]
    public String OptionContent { get => _OptionContent; set { if (OnPropertyChanging("OptionContent", value)) { _OptionContent = value; OnPropertyChanged("OptionContent"); } } }

    private DateTime _CreateTime;
    /// <summary>创建时间</summary>
    [DisplayName("创建时间")]
    [Description("创建时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("create_time", "创建时间", "")]
    public DateTime CreateTime { get => _CreateTime; set { if (OnPropertyChanging("CreateTime", value)) { _CreateTime = value; OnPropertyChanged("CreateTime"); } } }

    private DateTime _ModifyTime;
    /// <summary>修改时间</summary>
    [DisplayName("修改时间")]
    [Description("修改时间")]
    [DataObjectField(false, false, true, 0)]
    [BindColumn("modify_time", "修改时间", "")]
    public DateTime ModifyTime { get => _ModifyTime; set { if (OnPropertyChanging("ModifyTime", value)) { _ModifyTime = value; OnPropertyChanged("ModifyTime"); } } }
    #endregion

    #region 获取/设置 字段值
    /// <summary>获取/设置 字段值</summary>
    /// <param name="name">字段名</param>
    /// <returns></returns>
    public override Object this[String name]
    {
        get => name switch
        {
            "RecordId" => _RecordId,
            "QueId" => _QueId,
            "OptionId" => _OptionId,
            "OptionContent" => _OptionContent,
            "CreateTime" => _CreateTime,
            "ModifyTime" => _ModifyTime,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "RecordId": _RecordId = value.ToInt(); break;
                case "QueId": _QueId = value.ToInt(); break;
                case "OptionId": _OptionId = Convert.ToString(value); break;
                case "OptionContent": _OptionContent = Convert.ToString(value); break;
                case "CreateTime": _CreateTime = value.ToDateTime(); break;
                case "ModifyTime": _ModifyTime = value.ToDateTime(); break;
                default: base[name] = value; break;
            }
        }
    }
    #endregion

    #region 关联映射
    #endregion

    #region 扩展查询
    /// <summary>根据记录号查找</summary>
    /// <param name="recordId">记录号</param>
    /// <returns>实体对象</returns>
    public static QueOption FindByRecordId(Int32 recordId)
    {
        if (recordId < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.RecordId == recordId);

        // 单对象缓存
        return Meta.SingleCache[recordId];

        //return Find(_.RecordId == recordId);
    }

    /// <summary>根据试题id、选项id查找</summary>
    /// <param name="queId">试题id</param>
    /// <param name="optionId">选项id</param>
    /// <returns>实体对象</returns>
    public static QueOption FindByQueIdAndOptionId(Int32 queId, String optionId)
    {
        if (queId < 0) return null;
        if (optionId.IsNullOrEmpty()) return null;

        // 实体缓存
        if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.QueId == queId && e.OptionId.EqualIgnoreCase(optionId));

        return Find(_.QueId == queId & _.OptionId == optionId);
    }

    /// <summary>根据试题id查找</summary>
    /// <param name="queId">试题id</param>
    /// <returns>实体列表</returns>
    public static IList<QueOption> FindAllByQueId(Int32 queId)
    {
        if (queId < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < 1000) return Meta.Cache.FindAll(e => e.QueId == queId);

        return FindAll(_.QueId == queId);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="queId">试题id</param>
    /// <param name="optionId">选项id</param>
    /// <param name="start">创建时间开始</param>
    /// <param name="end">创建时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<QueOption> Search(Int32 queId, String optionId, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (queId >= 0) exp &= _.QueId == queId;
        if (!optionId.IsNullOrEmpty()) exp &= _.OptionId == optionId;
        exp &= _.CreateTime.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得试题选项表字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>记录号</summary>
        public static readonly Field RecordId = FindByName("RecordId");

        /// <summary>试题id</summary>
        public static readonly Field QueId = FindByName("QueId");

        /// <summary>选项id</summary>
        public static readonly Field OptionId = FindByName("OptionId");

        /// <summary>选项内容</summary>
        public static readonly Field OptionContent = FindByName("OptionContent");

        /// <summary>创建时间</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        /// <summary>修改时间</summary>
        public static readonly Field ModifyTime = FindByName("ModifyTime");

        static Field FindByName(String name) => Meta.Table.FindByName(name);
    }

    /// <summary>取得试题选项表字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>记录号</summary>
        public const String RecordId = "RecordId";

        /// <summary>试题id</summary>
        public const String QueId = "QueId";

        /// <summary>选项id</summary>
        public const String OptionId = "OptionId";

        /// <summary>选项内容</summary>
        public const String OptionContent = "OptionContent";

        /// <summary>创建时间</summary>
        public const String CreateTime = "CreateTime";

        /// <summary>修改时间</summary>
        public const String ModifyTime = "ModifyTime";
    }
    #endregion
}
