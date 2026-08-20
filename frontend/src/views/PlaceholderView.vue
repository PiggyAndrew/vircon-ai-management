<template>
  <el-empty :description="title + ' · 模块建设中（由对应 Agent 后续实现）'" />
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()
const title = computed(() => (route.meta.title as string) || '')
</script>
