<template>
	<div class="container py-4">
		<h2 class="mb-4">{{ title }}</h2>

		<LoadingSpinner v-if="loading" />

		<div v-else-if="error" class="alert alert-danger">
			{{ error }}
		</div>

		<div v-else>
			<slot></slot>
		</div>
	</div>
</template>

<script setup lang="ts">
import LoadingSpinner from './LoadingSpinner.vue';

defineProps<{
	title: string;
	loading: boolean;
	error?: string | null;
}>();
</script>
