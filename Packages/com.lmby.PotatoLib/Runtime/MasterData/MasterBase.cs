using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System;
using System.Text;
using System.Reflection;
using System.Runtime.CompilerServices;


#if UNITY_EDITOR
using UnityEditor;
using UnityEditorInternal;
#endif

#if UNITY_EDITOR
[assembly: InternalsVisibleTo("com.lmby.potatolib.Editor")]
#endif

namespace PotatoLib.MasterData
{
    public abstract class RecordBase
    {
        public static readonly int InvalidID = 0;

        [field: SerializeField]
        public int ID { get; private set; } = InvalidID;

        // レコード単体のチェック
        public virtual string OnCheckSingle() => string.Empty;
    }

    public abstract class MasterBase : ScriptableObject
    {
        internal abstract void ClearRecords();
        internal abstract void AddRecord(object record);
        internal abstract Type GetRecordType();
    }

    public abstract class MasterBase<TRecord> : MasterBase
        where TRecord : RecordBase

    {
        [SerializeField]
        internal List<TRecord> mContainer = new();
        public IReadOnlyList<TRecord> Records => mContainer;

        public TRecord GetById(int id)
        {
            var record = GetMatch(record => record.ID == id);
            Debug.Assert(record != null, $"ID({id})のレコードを見つけることができませんでした");
            return record;
        }

        public bool TryGetById(int id, out TRecord record)
        {
            record = GetById(id);
            return record != null;
        }

        public TRecord GetMatch(Func<TRecord, bool> match)
        {
            var record = mContainer.FirstOrDefault(match);
            return record;
        }

        #region Internal Accessor

        internal override void ClearRecords() => mContainer.Clear();
        internal override void AddRecord(object record) => mContainer.Add((TRecord)record);
        internal override Type GetRecordType() => typeof(TRecord);

        #endregion

        #region Checker
        // マスタ全体でのチェック
        protected virtual string OnCheckMultiple() => string.Empty;

        protected virtual void CheckBegin() { }
        protected virtual void CheckEnd() { }

        internal void Check()
        {
            CheckBegin();

            StringBuilder errorMessage = new();
            // レコード単体のエラーチェック
            foreach (var record in mContainer)
            {
                var checkResult = record.OnCheckSingle();
                if (string.IsNullOrEmpty(checkResult))
                    continue;

                errorMessage.AppendLine($"レコードチェックエラー ID({record.ID})\n{checkResult}");
            }

            // IDチェック
            foreach (var data in mContainer.Where(record => record.ID == RecordBase.InvalidID))
                errorMessage.AppendLine($"不正なID({RecordBase.InvalidID})が存在します");

            mContainer.GroupBy(record => record.ID)
                .Where(group => group.Count() > 1)
                .ToList()
                .ForEach(duplicateGroup =>
                {
                    errorMessage.AppendLine($"ID({duplicateGroup.Key})が重複しています");
                });

            // レコード複数チェック
            var checkResultMultiple = OnCheckMultiple();
            if (!string.IsNullOrEmpty(checkResultMultiple))
                errorMessage.AppendLine($"マスターデータチェックエラー{checkResultMultiple}");

            if (!string.IsNullOrEmpty(errorMessage.ToString()))
            {
                StringBuilder formatSb = new();
                formatSb.AppendLine($"====<{this.GetType()} Errors>=====================");
                formatSb.Append(errorMessage.ToString());
                formatSb.AppendLine($"==================================================");
                Debug.LogError(formatSb);
            }
            else
                Debug.Log($"<color=cyan> {this.GetType()} チェック処理終了. エラーなし</color>");

            CheckEnd();
        }
        #endregion
    }

#if UNITY_EDITOR

    [CustomEditor(typeof(MasterBase<>))]
    public class MasterBaseEditor : Editor
    {

        private ReorderableList mReorderableList = null;
        protected SerializedProperty mContainerProperty = null;
        private int mListWidth = 0;

        protected virtual void OnDrawHeaderCallback(Rect rect)
        {
            var type = serializedObject.targetObject.GetType();
            var method = type.BaseType.GetMethod("GetRecordType",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);
            var recordType = method.Invoke(serializedObject.targetObject, null) as Type;

            int index = 0;
            var fields = recordType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            foreach (var property in recordType.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            {
                if (property.Name == "ID") continue;

                var targetField = fields.FirstOrDefault(field => field.Name == $"<{property.Name}>k__BackingField");
                if (targetField == null) continue;

                var hasAttribute = targetField.GetCustomAttribute<SerializeField>() != null;
                if (!hasAttribute) continue;

                Rect propRect = new Rect(rect.x + 90 + (110 * index), rect.y, rect.width, rect.height);
                EditorGUI.LabelField(propRect, property.Name, EditorStyles.boldLabel);
                ++index;
            }

            //foreach (var property in recordType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
            //{
            //    if (property.Name == "ID") continue;
            //    var hasAttribute = property.GetCustomAttribute<SerializeField>() != null;
            //    if (!hasAttribute) continue;

            //    Rect propRect = new Rect(rect.x + 90 + (110 * index), rect.y, rect.width, rect.height);
            //    EditorGUI.LabelField(propRect, property.Name, EditorStyles.boldLabel);
            //    ++index;
            //}
        }

        protected virtual void OnDrawElementCallback(Rect rect, SerializedProperty element)
        {
            var type = serializedObject.targetObject.GetType();
            var method = type.BaseType.GetMethod("GetRecordType",
                System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Instance);
            var recordType = method.Invoke(serializedObject.targetObject, null) as Type;

            int index = 0;
                //foreach (var property in recordType.GetProperties(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
            foreach (var field in recordType.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
            {
                if (field.Name == "ID") continue;
                if (field.GetCustomAttribute<SerializeField>() == null) continue;

                Rect propRect = new Rect(rect.x + 70 + (110 * index), rect.y, 100, EditorGUIUtility.singleLineHeight);
                //SerializedProperty prop = element.FindPropertyRelative($"<{property.Name}>k__BackingField");
                SerializedProperty prop = element.FindPropertyRelative(field.Name);
                EditorGUI.PropertyField(propRect, prop, GUIContent.none);
                ++index;
            }
            mListWidth = 70 + (110 * (index - 1)) + 100;
        }

        private void OnEnable()
        {
            mContainerProperty = serializedObject.FindProperty("Container");

            mReorderableList = new ReorderableList(serializedObject, mContainerProperty,
                true,   // ドラッグで並べ替え可能 (draggable)
                true,   // ヘッダーを表示 (displayHeader)
                true,   // 追加ボタンを表示 (displayAddButton)
                true    // 削除ボタンを表示 (displayRemoveButton)
             ); ;

            mReorderableList.drawHeaderCallback = (Rect rect) =>
            {
                // テーブルヘッダーを独自に追加
                Rect idRect = new Rect(rect.x + 18, rect.y, 50, rect.height);
                EditorGUI.LabelField(idRect, "ID", EditorStyles.boldLabel);

                OnDrawHeaderCallback(rect);
            };

            mReorderableList.drawElementCallback = (Rect rect, int index, bool isActive, bool isFocused) =>
            {
                mListWidth = 0;
                rect.y += 2;
                SerializedProperty element = mContainerProperty.GetArrayElementAtIndex(index);

                SerializedProperty idProperty = element.FindPropertyRelative("<ID>k__BackingField");
                Rect idRect = new Rect(rect.x, rect.y, 50, EditorGUIUtility.singleLineHeight);
                EditorGUI.PropertyField(idRect, idProperty, GUIContent.none);

                OnDrawElementCallback(rect, element);
            };

            mReorderableList.elementHeightCallback = (int index) =>
            {
                return EditorGUIUtility.singleLineHeight + 4f;
            };
        }

        private Vector2 mScrollPosition = Vector2.zero;
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            mScrollPosition = EditorGUILayout.BeginScrollView(mScrollPosition, false, false);

            //mReorderableList.DoLayoutList();
            float width = mListWidth;
            float height = mReorderableList.GetHeight();
            var rect = GUILayoutUtility.GetRect(width, height);
            mReorderableList.DoList(rect);

            EditorGUILayout.EndScrollView();

            serializedObject.ApplyModifiedProperties();


            if (GUILayout.Button("ID再生成"))
            {
                for (int i = 0; i < mContainerProperty.arraySize; ++i)
                {
                    SerializedProperty element = mContainerProperty.GetArrayElementAtIndex(i);
                    SerializedProperty idProperty = element.FindPropertyRelative("<ID>k__BackingField");
                    idProperty.intValue = i + 1;

                    serializedObject.ApplyModifiedProperties();
                }
            }
        }
    }

#endif
}
