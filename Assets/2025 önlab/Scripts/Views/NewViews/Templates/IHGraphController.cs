using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections.LowLevel.Unsafe;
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
    public static IHGraphController Instance { get; private set; }

    [SerializeField] private Transform connectionsParent;
    [SerializeField] private GameObject connectionPrefab;
    [SerializeField] private Transform contentParent;
    [SerializeField] private GameObject taskNodePrefab;
    [SerializeField] private GameObject startNode;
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

    private void Awake()
    {
        Instance = this;
    }

    public void SelectIn(IHTaskNode node)
    {
        if (selectedInNode != null)
        {
            selectedInNode.ChangeColour(false, false);
        }

        selectedInNode = node;

        node.ChangeColour(false, true);

        TryCreateConnection();
    }

    public void SelectOut(IHTaskNode node)
    {
        if (selectedOutNode != null)
        {
            selectedOutNode.ChangeColour(true, false);
        }

        selectedOutNode = node;

        node.ChangeColour(true, true);

        TryCreateConnection();
    }

    private void TryCreateConnection()
    {
        if (selectedInNode == null || selectedOutNode == null)
            return;

        IHTaskNode fromNode = selectedOutNode;
        IHTaskNode toNode = selectedInNode;

        CreateConnection(fromNode, toNode);

        selectedInNode = null;
        selectedOutNode = null;
        fromNode.ChangeColour(true, false);
        toNode.ChangeColour(false, false);
    }

    private void CreateConnection(IHTaskNode fromNode, IHTaskNode toNode)
    {
        if (fromNode.Task.TaskId == "start")
        {
            TutorialTaskNetworkSync.CmdSetTutorialTaskIsFirst(toNode.Task.TaskId, true);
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
        if (connection == null || TutorialPresenter.GetTutorialMode() != TutorialMode.Editor)
            return;

        if (connection.fromNode.Task.TaskId == "start")
        {
            TutorialTaskNetworkSync.CmdSetTutorialTaskIsFirst(connection.toNode.Task.TaskId, false);
        }
        else
        {
            TutorialTaskNetworkSync.CmdRemoveNextTaskId(connection.fromNode.Task.TaskId, connection.toNode.Task.TaskId);
        }
    }

    public void DeleteVisualConnection(IHGraphConnection connection)
    {
        connection.fromNode.Task.NextTaskIds.Remove(connection.toNode.Task.TaskId);

        connections.Remove(connection);

        Destroy(connection.gameObject);
    }

    public void BuildGraph(IEnumerable<IHTutorialTaskGraphList> tasks)
    {
        ClearGraph();
        startNode.GetComponent<IHTaskNode>().Initialize(new IHTutorialTaskGraphList
        {
            TaskId = "start",
            Title = "Start",
            Description = "",
            NextTaskIds = tasks.Where(t => t.IsFirst).Select(t => t.TaskId).ToHashSet(),
            IsFirst = false
        });
        nodes.Add(startNode.GetComponent<IHTaskNode>());

        List<IHTutorialTaskGraphList> taskList = tasks.ToList();

        foreach (var task in taskList)
        {
            GameObject nodeObject = Instantiate(taskNodePrefab, contentParent);

            IHTaskNode node = nodeObject.GetComponent<IHTaskNode>();

            node.Initialize(task);

            nodes.Add(node);

            if (task.IsFirst)
            {
                startNode.GetComponent<IHTaskNode>().Task.NextTaskIds.Add(task.TaskId);
            }
        }

        PositionNodes();

        foreach (var fromNode in nodes)
        {
            foreach (string nextTaskId in fromNode.Task.NextTaskIds)
            {
                IHTaskNode toNode = nodes.FirstOrDefault(n => n.Task.TaskId == nextTaskId);

                CreateVisualConnection(fromNode, toNode);
            }
        }
    }

    private void PositionNodes()
    {
        HashSet<IHTaskNode> positionedNodes = new HashSet<IHTaskNode>();
        HashSet<IHTaskNode> positionNextNodes = new HashSet<IHTaskNode>();
        var startNodeTransform = startNode.GetComponent<RectTransform>().anchoredPosition;
        positionedNodes.Add(startNode.GetComponent<IHTaskNode>());

        foreach (var node in nodes)
        {
            if (node.Task != null && node.Task.IsFirst)
            {
                node.GetComponent<RectTransform>().anchoredPosition = new Vector2(
                    startNodeTransform.x + (horizontalIndex * horizontalSpacing),
                    startNodeTransform.y - (verticalIndex * verticalSpacing)
                );

                horizontalIndex++;
                positionedNodes.Add(node);

                foreach (var nextTaskId in node.Task.NextTaskIds)
                {
                    IHTaskNode nextNode = GetNodeByTaskId(nextTaskId);
                    if (nextNode != null && !positionedNodes.Contains(nextNode))
                    {
                        positionNextNodes.Add(nextNode);
                    }
                }
                positionNextNodes.Remove(node);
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
                    node.GetComponent<RectTransform>().anchoredPosition = new Vector2(
                        startNodeTransform.x + (horizontalIndex * horizontalSpacing),
                        startNodeTransform.y - (verticalIndex * verticalSpacing)
                    );

                    horizontalIndex++;
                    positionedNodes.Add(node);

                    foreach (var nextTaskId in node.Task.NextTaskIds)
                    {
                        IHTaskNode nextNode = GetNodeByTaskId(nextTaskId);
                        if (nextNode != null && !positionedNodes.Contains(nextNode))
                        {
                            nextLevelNodes.Add(nextNode);
                        }
                    }
                    nextLevelNodes.Remove(node);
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
                if (TutorialPresenter.GetTutorialMode() == TutorialMode.Editor)
                {
                    node.GetComponent<RectTransform>().anchoredPosition = new Vector2(
                        startNodeTransform.x + (horizontalIndex * horizontalSpacing),
                        startNodeTransform.y - (verticalIndex * verticalSpacing)
                    );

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

        foreach (IHTaskNode node in nodes)
        {
            if (node != null)
                Destroy(node.gameObject);
        }

        connections.Clear();
    }

    public void MovePanelToCurrentNode()
    {
        if (TutorialPresenter.GetTutorialMode() == TutorialMode.Editor)
        {
            RectTransform startRect = startNode.GetComponent<RectTransform>();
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
        IHTaskNode node = GetNodeByTaskId(args.taskId);

        if (node == null)
            return;

        node.Task.IsFirst = args.isFirst;

        if (args.isFirst)
        {
            startNode.GetComponent<IHTaskNode>().Task.NextTaskIds.Add(args.taskId);
            CreateVisualConnection(startNode.GetComponent<IHTaskNode>(), node);
        }
        else
        {
            startNode.GetComponent<IHTaskNode>().Task.NextTaskIds.Remove(args.taskId);
            IHGraphConnection connectionToRemove = connections.FirstOrDefault(c => c.fromNode == startNode.GetComponent<IHTaskNode>() && c.toNode == node);
            DeleteVisualConnection(connectionToRemove);
        }
    }

    public void OnTutorialTaskAdded(TutorialTaskAddedEventArgs args)
    {
        if (startNode == null)
            return;

        GameObject nodeObject = Instantiate(taskNodePrefab, contentParent);
        IHTaskNode node = nodeObject.GetComponent<IHTaskNode>();
        node.Initialize(IHTutorialTaskGraphList.fromDto(args.newTaskData));
        nodes.Add(node);

        var startNodeTransform = startNode.GetComponent<RectTransform>().anchoredPosition;
        node.GetComponent<RectTransform>().anchoredPosition = new Vector2(
            startNodeTransform.x + (horizontalIndex * horizontalSpacing),
            startNodeTransform.y - (verticalIndex * verticalSpacing)
        );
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