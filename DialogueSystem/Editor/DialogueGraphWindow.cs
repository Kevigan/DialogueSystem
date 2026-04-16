using System.Collections.Generic;
using DialogueSystem.Data.Graphs;
using DialogueSystem.Data.Nodes;
using DialogueSystem.Editor.Saving;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace DialogueSystem.Editor.Graph
{
    public class DialogueGraphWindow : EditorWindow
    {
        private DialogueGraphView _graphView;
        private Toolbar _toolbar;
        private ObjectField _graphField;
        private Button _saveButton;

        [SerializeField] private DialogueGraph _currentGraph;

        private bool _hasUnsavedChanges;
        private bool _suppressDirtyTracking;
        private bool _isHandlingClosePrompt;

        [MenuItem("Tools/Dialogue Graph")]
        public static void OpenWindow()
        {
            DialogueGraphWindow window = GetWindow<DialogueGraphWindow>(typeof(SceneView));
            window.minSize = new Vector2(500f, 300f);
            window.Show();
            window.UpdateWindowTitle();
        }

        public static void Open(DialogueGraph graph)
        {
            DialogueGraphWindow window = GetWindow<DialogueGraphWindow>(typeof(SceneView));
            window.minSize = new Vector2(500f, 300f);
            window.Show();
            window.LoadGraph(graph);
        }

        [OnOpenAsset]
        public static bool OnOpenAsset(int instanceID, int line)
        {
            DialogueGraph graph = EditorUtility.InstanceIDToObject(instanceID) as DialogueGraph;

            if (graph == null)
                return false;

            Open(graph);
            return true;
        }

        private void OnEnable()
        {
            rootVisualElement.style.flexDirection = FlexDirection.Column;

            CreateToolbar();
            CreateGraphView();

            if (_currentGraph != null)
            {
                LoadGraph(_currentGraph);
            }
            else
            {
                UpdateWindowTitle();
            }
        }

        private void OnDisable()
        {
            RemoveGraphView();
            RemoveToolbar();
        }

        private void Update()
        {
            if (_suppressDirtyTracking || _currentGraph == null)
                return;

            if (Selection.activeObject is DialogueNodeData nodeData && EditorUtility.IsDirty(nodeData))
            {
                SetDirtyState(true);
            }
        }

        private void OnDestroy()
        {
            PromptSaveIfNeeded();
        }

        private void CreateToolbar()
        {
            if (_toolbar != null)
                return;

            _toolbar = new Toolbar();

            _graphField = new ObjectField("Graph")
            {
                objectType = typeof(DialogueGraph),
                allowSceneObjects = false,
                value = _currentGraph
            };

            _graphField.RegisterValueChangedCallback(evt =>
            {
                DialogueGraph newGraph = evt.newValue as DialogueGraph;

                if (newGraph == _currentGraph)
                    return;

                if (!PromptSaveIfNeeded())
                {
                    _graphField.SetValueWithoutNotify(_currentGraph);
                    return;
                }

                LoadGraph(newGraph);
            });

            _saveButton = new Button(() =>
            {
                SaveCurrentGraph();
            })
            {
                text = "Save"
            };

            _toolbar.Add(_graphField);
            _toolbar.Add(_saveButton);

            rootVisualElement.Add(_toolbar);
        }

        private void RemoveToolbar()
        {
            if (_toolbar == null)
                return;

            rootVisualElement.Remove(_toolbar);
            _toolbar = null;
            _graphField = null;
            _saveButton = null;
        }

        private void CreateGraphView()
        {
            if (_graphView != null)
                return;

            _graphView = new DialogueGraphView
            {
                name = "Dialogue Graph View"
            };

            _graphView.style.flexGrow = 1;
            _graphView.OnGraphModified += HandleGraphModified;
            _graphView.OnUndoRedoRequested += HandleUndoRedoRequested;

            rootVisualElement.Add(_graphView);
        }

        private void RemoveGraphView()
        {
            if (_graphView == null)
                return;

            _graphView.OnGraphModified -= HandleGraphModified;
            _graphView.OnUndoRedoRequested -= HandleUndoRedoRequested;
            rootVisualElement.Remove(_graphView);
            _graphView = null;
        }

        private void HandleGraphModified()
        {
            if (_suppressDirtyTracking)
                return;

            SetDirtyState(true);
        }

        private void HandleUndoRedoRequested()
        {
            if (_currentGraph == null || _graphView == null)
                return;

            _suppressDirtyTracking = true;

            try
            {
                _graphView.ClearGraph();
                DialogueGraphSaveUtility.GetInstance(_graphView).LoadGraph(_currentGraph);
            }
            finally
            {
                _suppressDirtyTracking = false;
            }
        }

        private bool SaveCurrentGraph()
        {
            if (_currentGraph == null)
            {
                Debug.LogWarning("No DialogueGraph selected.");
                return false;
            }

            if (_graphView == null)
                return false;

            DialogueGraphSaveUtility saveUtility = DialogueGraphSaveUtility.GetInstance(_graphView);

            saveUtility.SyncGraphToAsset(_currentGraph);

            if (!ValidateBeforeSave())
                return false;

            saveUtility.WriteAssetChanges(_currentGraph);
            SetDirtyState(false);
            return true;
        }

        private bool ValidateBeforeSave()
        {
            if (_currentGraph == null)
                return false;

            bool isValid = _currentGraph.ValidateGraph(out List<string> messages);

            if (isValid)
                return true;

            string details = string.Join("\n- ", messages);
            string dialogMessage =
                "This dialogue graph has validation issues:\n\n- " +
                details +
                "\n\nDo you want to save anyway?";

            int option = EditorUtility.DisplayDialogComplex(
                "Validation Issues",
                dialogMessage,
                "Save Anyway",
                "Cancel",
                string.Empty);

            return option == 0;
        }

        private void LoadGraph(DialogueGraph graph)
        {
            _suppressDirtyTracking = true;

            _currentGraph = graph;

            if (_graphField != null && _graphField.value != graph)
            {
                _graphField.SetValueWithoutNotify(graph);
            }

            if (_graphView != null)
            {
                _graphView.ClearGraph();

                if (_currentGraph != null)
                {
                    DialogueGraphSaveUtility.GetInstance(_graphView).LoadGraph(_currentGraph);
                }
            }

            SetDirtyState(false);
            _suppressDirtyTracking = false;
        }

        private void SetDirtyState(bool isDirty)
        {
            if (_hasUnsavedChanges == isDirty)
                return;

            _hasUnsavedChanges = isDirty;
            UpdateWindowTitle();
        }

        private void UpdateWindowTitle()
        {
            string graphName = _currentGraph != null ? _currentGraph.name : "Dialogue Graph";
            string dirtySuffix = _hasUnsavedChanges ? " *" : string.Empty;
            titleContent = new GUIContent(graphName + dirtySuffix);
        }

        private bool PromptSaveIfNeeded()
        {
            if (_isHandlingClosePrompt)
                return true;

            if (!_hasUnsavedChanges)
                return true;

            _isHandlingClosePrompt = true;

            int option = EditorUtility.DisplayDialogComplex(
                "Unsaved Changes",
                "This dialogue graph has unsaved changes. What would you like to do?",
                "Save",
                "Discard",
                "Cancel");

            try
            {
                switch (option)
                {
                    case 0:
                        return SaveCurrentGraph();

                    case 1:
                        SetDirtyState(false);
                        return true;

                    default:
                        return false;
                }
            }
            finally
            {
                _isHandlingClosePrompt = false;
            }
        }
    }
}