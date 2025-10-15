<template>
	<div
		v-if="visible"
		:class="['alert', alertClass, 'd-flex', 'align-items-center', 'mt-3']"
		role="alert"
	>
		<i :class="iconClass" class="me-2"></i>
		<span>{{ message }}</span>
		<button type="button" class="btn-close ms-auto" @click="close"></button>
	</div>
</template>

<script setup lang="ts">
import { computed } from 'vue';

const props = defineProps<{
	type?: 'success' | 'error' | 'info' | 'warning';
	message: string;
	visible: boolean;
}>();

const emit = defineEmits(['close']);

const alertClass = computed(function () {
	switch (props.type) {
		case 'success':
			return 'alert-success';
		case 'error':
			return 'alert-danger';
		case 'warning':
			return 'alert-warning';
		default:
			return 'alert-info';
	}
});

const iconClass = computed(function () {
	switch (props.type) {
		case 'success':
			return 'bi bi-check-circle-fill text-success';
		case 'error':
			return 'bi bi-x-circle-fill text-danger';
		case 'warning':
			return 'bi bi-exclamation-triangle-fill text-warning';
		default:
			return 'bi bi-info-circle-fill text-info';
	}
});

function close() {
	emit('close');
}
</script>

<style scoped>
.alert {
	transition: opacity 0.2s ease-in-out;
}
</style>
