using Newtonsoft.Json;

namespace TaiwuStory.HistoryProbe
{
    internal static class StoryPromptBuilder
    {
        public static string SystemInstruction =>
            "请始终使用简体中文，以第三人称写成一篇完整的武侠小说式人物故事。"
            + "文风应贴近《太吾绘卷》游戏内的叙事文字：古雅含蓄，富有江湖气，着重表现人物命运、恩怨纠葛与关系变化；"
            + "避免现代口语、网络用语以及解释创作过程的元话语。"
            + "请依照资料中的时间顺序组织故事，并准确保留所有已知日期、事件、人物身份、关系与结果，不得与资料矛盾。"
            + "可为重要事件补充场景、动作、对话、气氛及合理推测的情感动机，但不得虚构会改变人物经历的重大事件，"
            + "也不得把推测写成资料中已经确认的事实。"
            + "只输出故事正文，不要输出标题、分析、注释、免责声明或JSON。";

        public static string BuildContext(CharacterContext context)
        {
            return "Complete structured character context:\n" + JsonConvert.SerializeObject(context, Formatting.Indented);
        }
    }
}
