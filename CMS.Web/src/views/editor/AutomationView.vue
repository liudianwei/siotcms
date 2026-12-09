<template>
  <el-row :gutter="16">
    <el-col :span="6">
      <el-card class="dark-card" style="margin-bottom: 12px;">
        <template #header>脚本节点树</template>
        <el-tree :data="scriptTree" :props="{ label: 'name', children: 'children' }" @node-click="selectScript" />
      </el-card>
      <el-card class="dark-card">
        <template #header>执行器节点 (ScriptExecuter)</template>
        <div class="exec-line">在线执行器: {{ executors.length }}</div>
        <div class="exec-line">运行中脚本: {{ executing.length }}</div>
        <el-button size="small" style="margin-top: 8px;" @click="loadExecuters">刷新状态</el-button>
      </el-card>
    </el-col>

    <el-col :span="18">
      <el-card class="dark-card">
        <template #header>
          <div class="row-between">
            <span>C# 脚本编辑器 (Monaco)</span>
            <div style="display: flex; gap: 8px;">
              <el-button size="small" @click="formatCode">格式化</el-button>
              <el-button size="small" type="primary" @click="checkDiagnostics">语法检查</el-button>
              <el-button size="small" type="success" @click="runScript">执行脚本</el-button>
            </div>
          </div>
        </template>
        <div ref="editorEl" style="height: 460px; border: 1px solid #303030;"></div>
      </el-card>
    </el-col>
  </el-row>
</template>

<script setup>
import { ref, onMounted, onBeforeUnmount } from 'vue';
import * as monaco from 'monaco-editor';
import { ElMessage } from 'element-plus';
import { scriptApi } from '../../api/cms';

const props = defineProps({ projectId: String });
const editorEl = ref(null);
let editor = null;

const scriptTree = ref([]);
const executors = ref([]);
const executing = ref([]);
const selectedNodeId = ref('');
const code = ref(`// CMS 2.37.8 Script\nusing System;\n\npublic class ScriptMain\n{\n    public void Execute()\n    {\n        Console.WriteLine("Hello CMS");\n    }\n}\n`);

async function loadTree() {
  try {
    const res = await scriptApi.getNodeTree({ projectId: props.projectId });
    const d = res?.data ?? res;
    scriptTree.value = Array.isArray(d) ? d : (d?.children || []);
  } catch {
    // ignore
  }
}

async function loadExecuters() {
  try {
    const [dRes, eRes] = await Promise.allSettled([
      scriptApi.discoverAll(),
      scriptApi.listExecuting(),
    ]);
    if (dRes.status === 'fulfilled') executors.value = dRes.value?.data ?? dRes.value ?? [];
    if (eRes.status === 'fulfilled') executing.value = eRes.value?.data ?? eRes.value ?? [];
  } catch {
    // ignore
  }
}

function selectScript(node) {
  if (node?.id) selectedNodeId.value = node.id;
  if (node?.content && editor) {
    editor.setValue(node.content);
  }
}

async function formatCode() {
  if (!editor) return;
  try {
    const res = await scriptApi.formatCode({ code: editor.getValue() });
    const formatted = res?.data ?? res?.code;
    if (typeof formatted === 'string') editor.setValue(formatted);
    ElMessage.success('格式化完成');
  } catch (err) {
    ElMessage.error(err.message);
  }
}

async function checkDiagnostics() {
  if (!editor) return;
  try {
    const res = await scriptApi.getDiagnostics({ code: editor.getValue() });
    const diags = res?.data ?? res ?? [];
    const list = Array.isArray(diags) ? diags : [];
    const model = editor.getModel();
    if (model) {
      monaco.editor.setModelMarkers(
        model,
        'cms-roslyn',
        list.map((d) => ({
          startLineNumber: (d.line ?? d.startLine ?? 0) + 1,
          startColumn: (d.column ?? d.startColumn ?? 0) + 1,
          endLineNumber: (d.endLine ?? d.line ?? 0) + 1,
          endColumn: (d.endColumn ?? d.column ?? 1) + 1,
          message: d.message || String(d),
          severity: monaco.MarkerSeverity.Error,
        }))
      );
    }
    ElMessage.info(`诊断完成，发现 ${list.length} 条信息`);
  } catch (err) {
    ElMessage.error(err.message);
  }
}

async function runScript() {
  if (!editor) return;
  try {
    await scriptApi.executeCommand({
      projectId: props.projectId,
      nodeId: selectedNodeId.value || undefined,
      code: editor.getValue(),
      command: 'run',
    });
    ElMessage.success('已下发脚本执行指令');
    loadExecuters();
  } catch (err) {
    ElMessage.error(err.message);
  }
}

onMounted(() => {
  editor = monaco.editor.create(editorEl.value, {
    value: code.value,
    language: 'csharp',
    theme: 'vs-dark',
    automaticLayout: true,
    minimap: { enabled: false },
  });
  loadTree();
  loadExecuters();
});

onBeforeUnmount(() => {
  editor?.dispose();
});
</script>

<style scoped>
.dark-card { background: #1d1e1f; border-color: #363637; color: #e5eaf3; }
.row-between { display: flex; justify-content: space-between; align-items: center; }
.exec-line { font-size: 13px; padding: 4px 0; }
</style>
