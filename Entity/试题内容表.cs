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

/// <summary>试题内容表</summary>
[Serializable]
[DataObject]
[Description("试题内容表")]
[BindIndex("IU_tq_que_content_que_id", true, "que_id")]
[BindTable("tq_que_content", Description = "试题内容表", ConnName = "QueDB", DbType = DatabaseType.None)]
public partial class QueContent
{
    #region 属性
    private Int32 _QueContentId;
    /// <summary>试题内容id</summary>
    [DisplayName("试题内容id")]
    [Description("试题内容id")]
    [DataObjectField(true, true, false, 0)]
    [BindColumn("que_content_id", "试题内容id", "")]
    public Int32 QueContentId { get => _QueContentId; set { if (OnPropertyChanging("QueContentId", value)) { _QueContentId = value; OnPropertyChanged("QueContentId"); } } }

    private Int32 _QueId;
    /// <summary>试题id</summary>
    [DisplayName("试题id")]
    [Description("试题id")]
    [DataObjectField(false, false, false, 0)]
    [BindColumn("que_id", "试题id", "")]
    public Int32 QueId { get => _QueId; set { if (OnPropertyChanging("QueId", value)) { _QueId = value; OnPropertyChanged("QueId"); } } }

    private String _Content;
    /// <summary>题干</summary>
    [DisplayName("题干")]
    [Description("题干")]
    [DataObjectField(false, false, true, 1073741823)]
    [BindColumn("Content", "题干", "")]
    public String Content { get => _Content; set { if (OnPropertyChanging("Content", value)) { _Content = value; OnPropertyChanged("Content"); } } }

    private String _ContentShort;
    /// <summary>题干简述</summary>
    [DisplayName("题干简述")]
    [Description("题干简述")]
    [DataObjectField(false, false, true, 200)]
    [BindColumn("content_short", "题干简述", "")]
    public String ContentShort { get => _ContentShort; set { if (OnPropertyChanging("ContentShort", value)) { _ContentShort = value; OnPropertyChanged("ContentShort"); } } }

    private String _Analyses;
    /// <summary>解析</summary>
    [DisplayName("解析")]
    [Description("解析")]
    [DataObjectField(false, false, true, 1073741823)]
    [BindColumn("Analyses", "解析", "")]
    public String Analyses { get => _Analyses; set { if (OnPropertyChanging("Analyses", value)) { _Analyses = value; OnPropertyChanged("Analyses"); } } }

    private String _Answer;
    /// <summary>答案</summary>
    [DisplayName("答案")]
    [Description("答案")]
    [DataObjectField(false, false, true, 1073741823)]
    [BindColumn("Answer", "答案", "")]
    public String Answer { get => _Answer; set { if (OnPropertyChanging("Answer", value)) { _Answer = value; OnPropertyChanged("Answer"); } } }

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
            "QueContentId" => _QueContentId,
            "QueId" => _QueId,
            "Content" => _Content,
            "ContentShort" => _ContentShort,
            "Analyses" => _Analyses,
            "Answer" => _Answer,
            "CreateTime" => _CreateTime,
            "ModifyTime" => _ModifyTime,
            _ => base[name]
        };
        set
        {
            switch (name)
            {
                case "QueContentId": _QueContentId = value.ToInt(); break;
                case "QueId": _QueId = value.ToInt(); break;
                case "Content": _Content = Convert.ToString(value); break;
                case "ContentShort": _ContentShort = Convert.ToString(value); break;
                case "Analyses": _Analyses = Convert.ToString(value); break;
                case "Answer": _Answer = Convert.ToString(value); break;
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
    /// <summary>根据试题内容id查找</summary>
    /// <param name="queContentId">试题内容id</param>
    /// <returns>实体对象</returns>
    public static QueContent FindByQueContentId(Int32 queContentId)
    {
        if (queContentId < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.QueContentId == queContentId);

        // 单对象缓存
        return Meta.SingleCache[queContentId];

        //return Find(_.QueContentId == queContentId);
    }

    /// <summary>根据试题id查找</summary>
    /// <param name="queId">试题id</param>
    /// <returns>实体对象</returns>
    public static QueContent FindByQueId(Int32 queId)
    {
        if (queId < 0) return null;

        // 实体缓存
        if (Meta.Session.Count < 1000) return Meta.Cache.Find(e => e.QueId == queId);

        return Find(_.QueId == queId);
    }
    #endregion

    #region 高级查询
    /// <summary>高级查询</summary>
    /// <param name="queId">试题id</param>
    /// <param name="start">创建时间开始</param>
    /// <param name="end">创建时间结束</param>
    /// <param name="key">关键字</param>
    /// <param name="page">分页参数信息。可携带统计和数据权限扩展查询等信息</param>
    /// <returns>实体列表</returns>
    public static IList<QueContent> Search(Int32 queId, DateTime start, DateTime end, String key, PageParameter page)
    {
        var exp = new WhereExpression();

        if (queId >= 0) exp &= _.QueId == queId;
        exp &= _.CreateTime.Between(start, end);
        if (!key.IsNullOrEmpty()) exp &= SearchWhereByKeys(key);

        return FindAll(exp, page);
    }
    #endregion

    #region 字段名
    /// <summary>取得试题内容表字段信息的快捷方式</summary>
    public partial class _
    {
        /// <summary>试题内容id</summary>
        public static readonly Field QueContentId = FindByName("QueContentId");

        /// <summary>试题id</summary>
        public static readonly Field QueId = FindByName("QueId");

        /// <summary>题干</summary>
        public static readonly Field Content = FindByName("Content");

        /// <summary>题干简述</summary>
        public static readonly Field ContentShort = FindByName("ContentShort");

        /// <summary>解析</summary>
        public static readonly Field Analyses = FindByName("Analyses");

        /// <summary>答案</summary>
        public static readonly Field Answer = FindByName("Answer");

        /// <summary>创建时间</summary>
        public static readonly Field CreateTime = FindByName("CreateTime");

        /// <summary>修改时间</summary>
        public static readonly Field ModifyTime = FindByName("ModifyTime");

        static Field FindByName(String name) => Meta.Table.FindByName(name);
    }

    /// <summary>取得试题内容表字段名称的快捷方式</summary>
    public partial class __
    {
        /// <summary>试题内容id</summary>
        public const String QueContentId = "QueContentId";

        /// <summary>试题id</summary>
        public const String QueId = "QueId";

        /// <summary>题干</summary>
        public const String Content = "Content";

        /// <summary>题干简述</summary>
        public const String ContentShort = "ContentShort";

        /// <summary>解析</summary>
        public const String Analyses = "Analyses";

        /// <summary>答案</summary>
        public const String Answer = "Answer";

        /// <summary>创建时间</summary>
        public const String CreateTime = "CreateTime";

        /// <summary>修改时间</summary>
        public const String ModifyTime = "ModifyTime";
    }
    #endregion
}
