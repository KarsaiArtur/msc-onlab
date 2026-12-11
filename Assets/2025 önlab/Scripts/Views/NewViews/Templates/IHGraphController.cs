using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class IHGraphController : MonoBehaviour
{
    public TutorialTaskNetworkSync TutorialTaskNetworkSync
    {
        get
        {
            return TutorialTaskNetworkSync.Instance;
        }
    }
    public TutorialPresenter TutorialPresenter
    {
        get
        {
            return AppInit.Instance.TutorialPresenter;
        }
    }
    public TutorialTaskPresenter TutorialTaskPresenter
    {
        get
        {
            return AppInit.Instance.TutorialTaskPresenter;
        }
    }
    public PlayerPresenter PlayerPresenter
    {
        get
        {
            return AppInit.Instance.PlayerPresenter;
        }
    }
    public PartyPresenter PartyPresenter
    {
        get
        {
            return AppInit.Instance.PartyPresenter;
        }
    }
    public static IHGraphController Instance { get; private set; }

    [SerializeField] private Transform connectionsParent;
    [SerializeField] private GameObject connectionPrefab;
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject taskNodePrefab;
    [SerializeField] private GameObject startNodeOne;
    [SerializeField] private TextMeshProUGUI startNodeOneText;
    [SerializeField] private GameObject startNodeTwo;
    [SerializeField] private TextMeshProUGUI startNodeTwoText;
    [SerializeField] private RectTransform contentParentRect;
    [SerializeField] private RectTransform viewport;

    private IHTaskNode selectedInNode;
    private IHTaskNode selectedOutNode;

    private readonly List<IHGraphConnection> connections = new();
    private readonly List<IHTaskNode> nodes = new();

    int horizontalIndex = 0;
    int verticalIndex = 1;
    int horizontalSpacing = 250;
    int verticalSpacing = 150;
    float currentZoom = 1f;

    public event Action<float> OnZoomChanged;

    TutorialMode tutorialMode;
    bool isCoop;
    CoopTaskPlayerType currentPlayerType;
    PartyRole currentPlayerRole;

    private void Awake()
    {
        Instance = this;
        tutorialMode = TutorialPresenter.GetTutorialMode();
        currentPlayerType = PartyPresenter.GetPartyMembers().FirstOrDefault(p => p.id == PlayerPresenter.GetCurrentPlayer().id).coopTaskPlayerType;
        currentPlayerRole = PartyPresenter.GetPartyMembers().FirstOrDefault(p => p.id == PlayerPresenter.GetCurrentPlayer().id).role;
    }

    public void SelectIn(IHTaskNode node)
    {
        if (selectedInNode != null)
        {
            selectedInNode.ChangeButtonColour(false, false);
        }

        selectedInNode = node;

        node.ChangeButtonColour(false, true);

        TryCreateConnection();
    }

    public void SelectOut(IHTaskNode node)
    {
        if (selectedOutNode != null)
        {
            selectedOutNode.ChangeButtonColour(true, false);
        }

        selectedOutNode = node;

        node.ChangeButtonColour(true, true);

        TryCreateConnection();
    }

    private void TryCreateConnection()
    {
        if (selectedInNode == null || selectedOutNode == null)
            return;

        if (selectedInNode != selectedOutNode)
            CreateConnection(selectedOutNode, selectedInNode);

        selectedOutNode.ChangeButtonColour(true, false);
        selectedInNode.ChangeButtonColour(false, false);
        selectedInNode = null;
        selectedOutNode = null;
    }

    private void CreateConnection(IHTaskNode fromNode, IHTaskNode toNode)
    {
        if (fromNode.Task.TaskId == "start")
        {
            TutorialTaskNetworkSync.CmdSetTutorialTaskIsFirst(toNode.Task.TaskId, true, CoopTaskPlayerType.PLAYER_ONE);
        }
        else if (fromNode.Task.TaskId == "start2")
        {
            TutorialTaskNetworkSync.CmdSetTutorialTaskIsFirst(toNode.Task.TaskId, true, CoopTaskPlayerType.PLAYER_TWO);
        }
        else
        {
            TutorialTaskNetworkSync.CmdAddNextTaskId(fromNode.Task.TaskId, toNode.Task.TaskId);
        }
    }

    private void CreateVisualConnection(IHTaskNode fromNode, IHTaskNode toNode)
    {
        GameObject connectionObject = Instantiate(connectionPrefab, connectionsParent);

        IHGraphConnection connection = connectionObject.GetComponent<IHGraphConnection>();

        connection.Initialize(fromNode, toNode);

        connections.Add(connection);
    }

    public void DeleteConnection(IHGraphConnection connection)
    {
        if (connection == null || tutorialMode != TutorialMode.Editor)
            return;

        if (connection.fromNode.Task.TaskId == "start" || connection.fromNode.Task.TaskId == "start2")
        {
            TutorialTaskNetworkSync.CmdSetTutorialTaskIsFirst(connection.toNode.Task.TaskId, false, CoopTaskPlayerType.NONE);
        }
        else
        {
            TutorialTaskNetworkSync.CmdRemoveNextTaskId(connection.fromNode.Task.TaskId, connection.toNode.Task.TaskId);
        }
    }

    public void DeleteVisualConnection(IHGraphConnection connection)
    {
        if (connection == null)
            return;

        connection.fromNode.Task.NextTaskIds.Remove(connection.toNode.Task.TaskId);

        connections.Remove(connection);

        Destroy(connection.gameObject);
    }

    public void BuildGraph(IEnumerable<IHTutorialTaskGraphList> tasks)
    {
        ClearGraph();

        isCoop = TutorialPresenter.GetTutorial().isCoop;

        InitStartNodes(tasks);

        List<IHTutorialTaskGraphList> taskList = new();

        if (tutorialMode == TutorialMode.Editor || !isCoop || currentPlayerRole == PartyRole.Teacher)
        {
            taskList = tasks.ToList();
        }
        else if (currentPlayerType != CoopTaskPlayerType.PLAYER_TWO)
        {
            taskList = tasks.Where(t => t.TaskPlayerType == CoopTaskPlayerType.PLAYER_ONE).ToList();
        }
        else
        {
            taskList = tasks.Where(t => t.TaskPlayerType == CoopTaskPlayerType.PLAYER_TWO).ToList();
        }

        foreach (var task in taskList)
        {
            GameObject nodeObject = Instantiate(taskNodePrefab, contentParent);

            IHTaskNode node = nodeObject.GetComponent<IHTaskNode>();

            node.Initialize(task, currentPlayerRole == PartyRole.Teacher);

            nodes.Add(node);

            if (task.IsFirst && (task.TaskPlayerType == CoopTaskPlayerType.PLAYER_ONE || !isCoop) && (currentPlayerRole == PartyRole.Teacher || !(tutorialMode == TutorialMode.Play && currentPlayerType == CoopTaskPlayerType.PLAYER_TWO)))
            {
                startNodeOne.GetComponent<IHTaskNode>().Task.NextTaskIds.Add(task.TaskId);
            }
            else if (task.IsFirst && task.TaskPlayerType == CoopTaskPlayerType.PLAYER_TWO && (currentPlayerRole == PartyRole.Teacher || !(tutorialMode == TutorialMode.Play && currentPlayerType != CoopTaskPlayerType.PLAYER_TWO)))
            {
                startNodeTwo.GetComponent<IHTaskNode>().Task.NextTaskIds.Add(task.TaskId);
            }
        }

        PositionAllNodes();

        foreach (var fromNode in nodes)
        {
            foreach (string nextTaskId in fromNode.Task.NextTaskIds)
            {
                IHTaskNode toNode = nodes.FirstOrDefault(n => n.Task.TaskId == nextTaskId);

                if (!isCoop || fromNode.Task.TaskPlayerType == toNode.Task.TaskPlayerType)
                    CreateVisualConnection(fromNode, toNode);
            }
        }
    }

    void InitStartNodes(IEnumerable<IHTutorialTaskGraphList> tasks)
    {
        if (tutorialMode == TutorialMode.Editor || currentPlayerRole == PartyRole.Teacher)
        {
            InitStartNode(tasks, startNodeOne, "start", CoopTaskPlayerType.PLAYER_ONE);

            if (isCoop)
            {
                contentParent.localPosition = new Vector3(25, 225, 0);
                startNodeOneText.gameObject.SetActive(true);
                startNodeTwo.SetActive(true);

                InitStartNode(tasks, startNodeTwo, "start2", CoopTaskPlayerType.PLAYER_TWO);
            }
            else
            {
                contentParent.localPosition = new Vector3(-335, 225, 0);
                startNodeOneText.gameObject.SetActive(false);
                startNodeTwo.SetActive(false);
            }
        }
        else
        {
            if (currentPlayerType == CoopTaskPlayerType.PLAYER_ONE || !isCoop)
            {
                contentParent.localPosition = new Vector3(-335, 225, 0);
                startNodeOneText.gameObject.SetActive(false);
                startNodeTwo.SetActive(false);

                InitStartNode(tasks, startNodeOne, "start", CoopTaskPlayerType.PLAYER_ONE);
            }
            else if (currentPlayerType == CoopTaskPlayerType.PLAYER_TWO)
            {
                contentParent.localPosition = new Vector3(-45, 225, 0);
                startNodeTwoText.gameObject.SetActive(false);
                startNodeOne.SetActive(false);

                InitStartNode(tasks, startNodeTwo, "start2", CoopTaskPlayerType.PLAYER_TWO);
            }
        }
    }

    void InitStartNode(IEnumerable<IHTutorialTaskGraphList> tasks, GameObject startNode, string taskId, CoopTaskPlayerType coopTaskPlayerType)
    {
        startNode.GetComponent<IHTaskNode>().Initialize(new IHTutorialTaskGraphList
        {
            TaskId = taskId,
            Title = "Start",
            Description = "",
            NextTaskIds = tasks.Where(t => t.IsFirst && t.TaskPlayerType == coopTaskPlayerType).Select(t => t.TaskId).ToHashSet(),
            IsFirst = false,
            TaskPlayerType = coopTaskPlayerType
        }, false);
        nodes.Add(startNode.GetComponent<IHTaskNode>());
    }

    private void PositionAllNodes()
    {
        HashSet<IHTaskNode> positionedNodes = new HashSet<IHTaskNode>();
        HashSet<IHTaskNode> positionNextNodes = new HashSet<IHTaskNode>();
        var startNodeOneTransform = startNodeOne.GetComponent<RectTransform>().anchoredPosition;
        var startNodeTwoTransform = startNodeTwo.GetComponent<RectTransform>().anchoredPosition;
        positionedNodes.Add(startNodeOne.GetComponent<IHTaskNode>());
        positionedNodes.Add(startNodeTwo.GetComponent<IHTaskNode>());

        foreach (var node in nodes)
        {
            if (node.Task != null && node.Task.IsFirst && (node.Task.TaskPlayerType == CoopTaskPlayerType.PLAYER_ONE || !isCoop))
            {
                PositionNodes(node, startNodeOneTransform, positionedNodes, positionNextNodes, +1, true);
            }
        }

        while (positionNextNodes.Count > 0)
        {
            verticalIndex++;
            horizontalIndex = 0;
            HashSet<IHTaskNode> nextLevelNodes = new HashSet<IHTaskNode>();

            foreach (var node in positionNextNodes)
            {
                if (!positionedNodes.Contains(node))
                {
                    PositionNodes(node, startNodeOneTransform, positionedNodes, nextLevelNodes, +1, true);
                }
            }
            positionNextNodes = nextLevelNodes;
        }

        horizontalIndex = 0;
        verticalIndex = 1;

        if (isCoop)
        {
            foreach (var node in nodes)
            {
                if (node.Task != null && node.Task.IsFirst && node.Task.TaskPlayerType == CoopTaskPlayerType.PLAYER_TWO)
                {
                    if (tutorialMode == TutorialMode.Editor || currentPlayerRole == PartyRole.Teacher)
                    {
                        PositionNodes(node, startNodeTwoTransform, positionedNodes, positionNextNodes, -1, false);
                    }
                    else
                    {
                        PositionNodes(node, startNodeTwoTransform, positionedNodes, positionNextNodes, +1, false);
                    }
                }
            }
        }

        while (positionNextNodes.Count > 0)
        {
            verticalIndex++;
            horizontalIndex = 0;
            HashSet<IHTaskNode> nextLevelNodes = new HashSet<IHTaskNode>();

            foreach (var node in positionNextNodes)
            {
                if (!positionedNodes.Contains(node))
                {
                    if (tutorialMode == TutorialMode.Editor)
                    {
                        PositionNodes(node, startNodeTwoTransform, positionedNodes, nextLevelNodes, -1, false);
                    }
                    else
                    {
                        PositionNodes(node, startNodeTwoTransform, positionedNodes, nextLevelNodes, +1, false);
                    }
                }
            }
            positionNextNodes = nextLevelNodes;
        }

        verticalIndex = 0;
        horizontalIndex = 1;

        foreach (var node in nodes)
        {
            if (!positionedNodes.Contains(node))
            {
                if (tutorialMode == TutorialMode.Editor)
                {
                    SetNodePosition(node, startNodeOneTransform, +horizontalIndex * horizontalSpacing, -verticalIndex * verticalSpacing);

                    horizontalIndex++;
                    positionedNodes.Add(node);
                }
                else
                {
                    node.gameObject.SetActive(false);
                }

            }
        }
    }

    void PositionNodes(IHTaskNode node, Vector2 startNodeTransform, HashSet<IHTaskNode> positionedNodes, HashSet<IHTaskNode> positionNextNodes, int multiplier, bool isPlayerOne)
    {
        SetNodePosition(node, startNodeTransform, multiplier * horizontalIndex * horizontalSpacing, -verticalIndex * verticalSpacing);

        horizontalIndex++;
        positionedNodes.Add(node);

        foreach (var nextTaskId in node.Task.NextTaskIds)
        {
            IHTaskNode nextNode = GetNodeByTaskId(nextTaskId);
            if (nextNode != null && !positionedNodes.Contains(nextNode)
                && ((isPlayerOne && (nextNode.Task.TaskPlayerType == CoopTaskPlayerType.PLAYER_ONE || !isCoop))
                    || (!isPlayerOne && nextNode.Task.TaskPlayerType == CoopTaskPlayerType.PLAYER_TWO)))
            {
                positionNextNodes.Add(nextNode);
            }
        }
        positionNextNodes.Remove(node);
    }

    void SetNodePosition(IHTaskNode node, Vector2 startNodeTransform, float horizontalPos, float verticalPos)
    {
        node.GetComponent<RectTransform>().anchoredPosition = new Vector2(
            startNodeTransform.x + horizontalPos,
            startNodeTransform.y + verticalPos
        );
    }

    private IHTaskNode GetNodeByTaskId(string taskId)
    {
        return nodes.FirstOrDefault(n => n.Task != null && n.Task.TaskId == taskId);
    }

    private void ClearGraph()
    {
        foreach (IHGraphConnection connection in connections)
        {
            if (connection != null)
                Destroy(connection.gameObject);
        }

        nodes.Remove(startNodeOne.GetComponent<IHTaskNode>());
        nodes.Remove(startNodeTwo.GetComponent<IHTaskNode>());

        foreach (IHTaskNode node in nodes)
        {
            if (node != null)
                Destroy(node.gameObject);
        }

        horizontalIndex = 0;
        verticalIndex = 1;

        connections.Clear();
        nodes.Clear();
    }

    public void MovePanelToCurrentNode()
    {
        if (tutorialMode == TutorialMode.Editor)
        {
            RectTransform startRect = startNodeOne.GetComponent<RectTransform>();
            Vector3 startWorldPosition = startRect.position;
            Vector3 viewportCenterWorldPosition = viewport.TransformPoint(viewport.rect.center);
            Vector3 offset = viewportCenterWorldPosition - startWorldPosition;
            contentParent.position += offset;
        }
        else
        {
            TutorialTaskPresenter.IncrementCurrentTask();
            var currentTask = TutorialTaskPresenter.GetCurrentTask();
            if (currentTask == null)
                return;
            var currentNode = GetNodeByTaskId(currentTask.id);

            RectTransform nodeRect = currentNode.GetComponent<RectTransform>();
            Vector3 nodeWorldPosition = nodeRect.position;
            Vector3 viewportCenterWorldPosition = viewport.TransformPoint(viewport.rect.center);
            Vector3 offset = viewportCenterWorldPosition - nodeWorldPosition;
            contentParent.position += offset;
        }
    }

    public void ZoomIn()
    {
        SetZoom(currentZoom + 0.1f);
    }

    public void ZoomOut()
    {
        SetZoom(currentZoom - 0.1f);
    }

    public void SetZoom(float zoom)
    {
        currentZoom = Mathf.Clamp(zoom, 0.5f, 2.0f);

        contentParent.localScale = Vector3.one * currentZoom;
        OnZoomChanged?.Invoke(currentZoom);
    }

    public void OnNextTaskIdsChanged(NextTaskIdsChangedEventArgs args)
    {
        foreach (var taskNode in nodes)
        {
            taskNode.ChangeBorderColour();
        }

        IHTaskNode fromNode = GetNodeByTaskId(args.taskId);

        if (fromNode == null)
            return;

        List<string> currentNextTaskIds = new List<string>(fromNode.Task.NextTaskIds);

        foreach (string nextTaskId in currentNextTaskIds)
        {
            if (!args.nextTaskIds.Contains(nextTaskId))
            {
                IHTaskNode toNode = GetNodeByTaskId(nextTaskId);
                IHGraphConnection connectionToRemove = connections.FirstOrDefault(c => c.fromNode == fromNode && c.toNode == toNode);
                DeleteVisualConnection(connectionToRemove);
            }
        }
        foreach (string nextTaskId in args.nextTaskIds)
        {
            if (!currentNextTaskIds.Contains(nextTaskId))
            {
                IHTaskNode toNode = GetNodeByTaskId(nextTaskId);
                CreateVisualConnection(fromNode, toNode);
            }
        }

        fromNode.Task.NextTaskIds = new HashSet<string>(args.nextTaskIds);
    }

    public void OnTutorialTaskIsFirstChanged(TaskIsFirstChangedEventArgs args)
    {
        foreach (var taskNode in nodes)
        {
            taskNode.ChangeBorderColour();
        }

        IHTaskNode node = GetNodeByTaskId(args.taskId);

        if (node == null)
            return;

        node.Task.IsFirst = args.isFirst;
        if (isCoop)
            node.Task.TaskPlayerType = args.taskPlayerType;

        if (args.isFirst && (args.taskPlayerType == CoopTaskPlayerType.PLAYER_ONE || !isCoop))
        {
            startNodeOne.GetComponent<IHTaskNode>().Task.NextTaskIds.Add(args.taskId);
            CreateVisualConnection(startNodeOne.GetComponent<IHTaskNode>(), node);
        }
        else if (args.isFirst && args.taskPlayerType == CoopTaskPlayerType.PLAYER_TWO)
        {
            startNodeTwo.GetComponent<IHTaskNode>().Task.NextTaskIds.Add(args.taskId);
            CreateVisualConnection(startNodeTwo.GetComponent<IHTaskNode>(), node);
        }
        else
        {
            startNodeOne.GetComponent<IHTaskNode>().Task.NextTaskIds.Remove(args.taskId);
            IHGraphConnection connectionToRemove = connections.FirstOrDefault(c => c.fromNode == startNodeOne.GetComponent<IHTaskNode>() && c.toNode == node);
            DeleteVisualConnection(connectionToRemove);
            if (isCoop)
            {
                startNodeTwo.GetComponent<IHTaskNode>().Task.NextTaskIds.Remove(args.taskId);
                connectionToRemove = connections.FirstOrDefault(c => c.fromNode == startNodeTwo.GetComponent<IHTaskNode>() && c.toNode == node);
                DeleteVisualConnection(connectionToRemove);
            }
        }
    }

    public void OnTutorialTaskAdded(TutorialTaskAddedEventArgs args)
    {
        if (startNodeOne == null)
            return;

        GameObject nodeObject = Instantiate(taskNodePrefab, contentParent);
        IHTaskNode node = nodeObject.GetComponent<IHTaskNode>();
        node.Initialize(IHTutorialTaskGraphList.fromDto(args.newTaskData), false);
        nodes.Add(node);

        SetNodePosition(node, startNodeOne.GetComponent<RectTransform>().anchoredPosition, +horizontalIndex * horizontalSpacing, -verticalIndex * verticalSpacing);
        horizontalIndex++;
    }

    public void OnTutorialTaskRemoved(TutorialTaskRemovedEventArgs args)
    {
        IHTaskNode node = GetNodeByTaskId(args.taskId);

        if (node == null)
            return;

        List<IHGraphConnection> connectionsToRemove = connections.Where(c => c.fromNode == node || c.toNode == node).ToList();

        foreach (IHGraphConnection connection in connectionsToRemove)
        {
            DeleteVisualConnection(connection);
        }

        nodes.Remove(node);
        Destroy(node.gameObject);
    }
}