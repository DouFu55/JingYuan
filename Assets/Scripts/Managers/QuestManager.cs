using System.Collections.Generic;
using UnityEngine;

public struct Quest
{
    public int Id;
    public string Title;
    public string Content;
}

public class QuestManager
{
    private static QuestManager instance;
    public static QuestManager Instance
    {
        get
        {
            if (instance == null)
                instance = new QuestManager();
            return instance;
        }
    }

    private List<Quest> allQuests = new List<Quest>
    {
        new Quest {Id = 1, Title = "探索任务", Content = "请前往教学楼进行探索。" },
        new Quest {Id = 2, Title = "美术教室", Content = "寻找有用的任务道具。" },
        new Quest {Id = 3, Title = "其他线索", Content = "继续寻找其他线索。" },
        new Quest {Id = 4, Title = "移动画架", Content = "按照提示移动画架。" },
        new Quest {Id = 5, Title = "事件回忆", Content = "到底发生了什么？" },
        new Quest {Id = 6, Title = "快躲起来", Content = "寻找柜子进行躲藏。" },
        new Quest {Id = 7, Title = "镜廊探秘", Content = "离开柜子,前往二楼走廊尽头查看奇怪的镜子。" },
        new Quest {Id = 8, Title = "寻找柜子", Content = "在二楼寻找07号储物柜。" },
        new Quest {Id = 9, Title = "快速合成", Content = "前往化学教室。" },
        new Quest {Id = 10, Title = "快速合成", Content = "前往化学教室。" },
        new Quest {Id = 11, Title = "紧急逃脱", Content = "按[Q]使用[镇定剂]减缓雾魇行动，从实验室逃脱并抵达体育馆。" },
        new Quest {Id = 12, Title = "声音密码", Content = "仔细聆听声音，解开体育馆中的储物柜。" },
        new Quest {Id = 13, Title = "标签线索", Content = "前往体育器材室。" },
        new Quest {Id = 14, Title = "便签寻室", Content = "根据便签纸上的信息前往房间。" },
        new Quest {Id = 15, Title = "文件揭露", Content = "打开保险柜取得《镜渊计划同意书》。" },
    };

    private const string CURRENT_QUEST_KEY = "CurrentQuestId";

    public Quest? CurrentQuest
    {
        get
        {
            int id = PlayerPrefs.GetInt(CURRENT_QUEST_KEY, -1);
            if (id == -1)
                return null;

            return allQuests.Find(q => q.Id == id);
        }
        set
        {
            if (value.HasValue)
            {
                PlayerPrefs.SetInt(CURRENT_QUEST_KEY, value.Value.Id);
            }
            else
            {
                PlayerPrefs.DeleteKey(CURRENT_QUEST_KEY);
            }
            PlayerPrefs.Save();
        }
    }

    public void SetCurrentQuest(int questId)
    {
        Quest foundQuest = allQuests.Find(q => q.Id == questId);
        if (foundQuest.Id != 0) // 确保找到了任务
        {
            CurrentQuest = foundQuest;
        }
    }

    public void SetAndShowNexQuest(int id)
    {
        Notice notice = GameObject.Find("Canvas")?.GetComponent<Notice>();
        // 设置任务
        QuestManager.Instance.SetCurrentQuest(id);
        // 获取任务
        var currentQuest = QuestManager.Instance.CurrentQuest;
        // 显示当前任务
        notice.ShowNotice(currentQuest.Value.Title, currentQuest.Value.Content, true, 0.5f, 5f);

    }

    public List<Quest> GetAllQuests() => allQuests;
}
