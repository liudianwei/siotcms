<template>
  <el-row :gutter="12">
    <el-col :span="5">
      <el-card class="dark-card" style="margin-bottom: 12px">
        <template #header>视图节点树 (View)</template>
        <el-tree
          :data="viewTree"
          :props="{ label: 'name', children: 'children' }"
          highlight-current
          @node-click="selectNode"
        />
      </el-card>
      <el-card class="dark-card">
        <template #header>组件库 (Widgets)</template>
        <div class="palette">
          <el-button
            v-for="item in widgetPalette"
            :key="item.type"
            size="small"
            plain
            @click="addCanvasElement(item)"
          >
            + {{ item.label }}
          </el-button>
        </div>
      </el-card>
    </el-col>

    <el-col :span="13">
      <el-card class="dark-card">
        <template #header>
          <div class="header-row">
            <span>UI 组态画布 ({{ selectedNode?.name || $route.params.pageId || '默认画布' }})</span>
            <div class="toolbar">
              <el-button size="small" @click="clearCanvas">清空</el-button>
              <el-button type="primary" size="small" :loading="saving" @click="saveCanvas">保存页面</el-button>
            </div>
          </div>
        </template>
        <div class="designer-stage" @mousedown.self="selectedElement = null">
          <div
            v-for="el in elements"
            :key="el.id"
            class="canvas-item"
            :class="{ active: selectedElement?.id === el.id }"
            :style="{
              left: el.x + 'px',
              top: el.y + 'px',
              width: el.w + 'px',
              height: el.h + 'px',
              background: el.bgColor,
              color: el.textColor,
              borderColor: el.type === 'indicator' ? (el.active ? '#67c23a' : '#909399') : undefined,
            }"
            @mousedown.stop="startDrag(el, $event)"
          >
            <span v-if="el.type === 'indicator'" class="dot" />
            <span>{{ el.text }}</span>
            <span v-if="el.bindingVar" class="var-tag">{{ el.bindingVar }}</span>
          </div>
        </div>
      </el-card>
    </el-col>

    <el-col :span="6">
      <el-card class="dark-card">
        <template #header>属性与变量绑定</template>
        <el-form v-if="selectedElement" label-width="76px" size="small">
          <el-form-item label="组件类型"><el-tag>{{ selectedElement.type }}</el-tag></el-form-item>
          <el-form-item label="显示文本"><el-input v-model="selectedElement.text" /></el-form-item>
          <el-form-item label="绑定变量"><el-input v-model="selectedElement.bindingVar" placeholder="如 Tag_01" /></el-form-item>
          <el-form-item label="X / Y">
            <div class="xy-row">
              <el-input-number v-model="selectedElement.x" :min="0" controls-position="right" style="width: 90px" />
              <el-input-number v-model="selectedElement.y" :min="0" controls-position="right" style="width: 90px" />
            </div>
          </el-form-item>
          <el-form-item label="宽 / 高">
            <div class="xy-row">
              <el-input-number v-model="selectedElement.w" :min="32" controls-position="right" style="width: 90px" />
              <el-input-number v-model="selectedElement.h" :min="24" controls-position="right" style="width: 90px" />
            </div>
          </el-form-item>
          <el-form-item label="背景色"><el-input v-model="selectedElement.bgColor" /></el-form-item>
          <el-form-item label="文字色"><el-input v-model="selectedElement.textColor" /></el-form-item>
          <el-form-item>
            <el-button type="danger" plain size="small" @click="removeSelected">删除控件</el-button>
          </el-form-item>
        </el-form>
        <el-empty v-else description="点击画布中的控件以编辑属性" :image-size="60" />
      </el-card>
    </el-col>
  </el-row>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { useRouter, useRoute } from 'vue-router';
import { ElMessage } from 'element-plus';
import { viewApi } from '../../api/cms';

const props = defineProps({ projectId: String });
const router = useRouter();
const route = useRoute();
const viewTree = ref([]);
const selectedNode = ref(null);
const elements = ref([]);
const selectedElement = ref(null);
const saving = ref(false);

const widgetPalette = [
  { type: 'text', label: '文本标签', w: 140, h: 36, bgColor: 'transparent', textColor: '#e5eaf3' },
  { type: 'value', label: '数值显示', w: 160, h: 42, bgColor: '#262729', textColor: '#67c23a' },
  { type: 'button', label: '控制按钮', w: 120, h: 38, bgColor: '#409eff', textColor: '#ffffff' },
  { type: 'indicator', label: '状态指示灯', w: 130, h: 36, bgColor: '#262729', textColor: '#e5eaf3' },
  { type: 'chart', label: '趋势图表框', w: 280, h: 160, bgColor: '#1b1d20', textColor: '#909399' },
];

onMounted(async () => {
  try {
    const res = await viewApi.getTree({ projectId: props.projectId });
    const d = res?.data ?? res;
    viewTree.value = Array.isArray(d) ? d : (d?.children || []);
    if (route.params.pageId) {
      await loadNode(String(route.params.pageId));
    }
  } catch {
    // ignore offline
  }
});

async function loadNode(nodeId) {
  try {
    const res = await viewApi.getNode({ projectId: props.projectId, nodeId });
    const d = res?.data ?? res;
    if (d && Array.isArray(d.elements)) {
      elements.value = d.elements;
    }
  } catch {
    // ignore
  }
}

function selectNode(node) {
  selectedNode.value = node;
  if (node?.id) {
    router.push(`/editing/project/${props.projectId}/page/${node.id}`);
    loadNode(String(node.id));
  }
}

function addCanvasElement(template) {
  const idx = elements.value.length;
  const el = {
    id: `el_${Date.now()}_${idx}`,
    type: template.type,
    text: template.label,
    bindingVar: '',
    x: 24 + (idx % 5) * 28,
    y: 24 + (idx % 6) * 24,
    w: template.w,
    h: template.h,
    bgColor: template.bgColor,
    textColor: template.textColor,
    active: true,
  };
  elements.value.push(el);
  selectedElement.value = el;
}

function startDrag(el, downEvent) {
  selectedElement.value = el;
  const startX = downEvent.clientX;
  const startY = downEvent.clientY;
  const origX = el.x;
  const origY = el.y;

  const onMove = (moveEvent) => {
    el.x = Math.max(0, origX + (moveEvent.clientX - startX));
    el.y = Math.max(0, origY + (moveEvent.clientY - startY));
  };
  const onUp = () => {
    window.removeEventListener('mousemove', onMove);
    window.removeEventListener('mouseup', onUp);
  };
  window.addEventListener('mousemove', onMove);
  window.addEventListener('mouseup', onUp);
}

function removeSelected() {
  if (!selectedElement.value) return;
  elements.value = elements.value.filter((x) => x.id !== selectedElement.value.id);
  selectedElement.value = null;
}

function clearCanvas() {
  elements.value = [];
  selectedElement.value = null;
}

async function saveCanvas() {
  saving.value = true;
  try {
    await viewApi.saveNode({
      projectId: props.projectId,
      nodeId: selectedNode.value?.id || route.params.pageId || 'home',
      elements: elements.value,
    });
    ElMessage.success('页面节点已保存');
  } catch (err) {
    ElMessage.error(err.message || '保存失败');
  } finally {
    saving.value = false;
  }
}
</script>

<style scoped>
.dark-card { background: #1d1e1f; border-color: #363637; color: #e5eaf3; }
.header-row { display: flex; justify-content: space-between; align-items: center; }
.toolbar { display: flex; gap: 8px; }
.palette { display: flex; flex-direction: column; gap: 8px; }
.palette .el-button { margin-left: 0; justify-content: flex-start; }
.designer-stage {
  position: relative;
  min-height: 520px;
  border: 1px dashed #3a3d42;
  border-radius: 6px;
  background-image: radial-gradient(#2c2e33 1px, transparent 1px);
  background-size: 16px 16px;
  overflow: hidden;
}
.canvas-item {
  position: absolute;
  border: 1px solid #4c4d4f;
  border-radius: 4px;
  padding: 4px 8px;
  cursor: move;
  user-select: none;
  display: flex;
  align-items: center;
  gap: 6px;
  font-size: 13px;
  box-sizing: border-box;
}
.canvas-item.active {
  outline: 2px solid #409eff;
}
.dot {
  width: 10px;
  height: 10px;
  border-radius: 50%;
  background: #67c23a;
  display: inline-block;
}
.var-tag {
  margin-left: auto;
  font-size: 11px;
  opacity: 0.75;
}
.xy-row { display: flex; gap: 6px; }
</style>
