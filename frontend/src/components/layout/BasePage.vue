<template>
	<div class="container py-4 position-relative">
		<h2 class="text-center mb-4">{{ title }}</h2>

		<transition name="fade" mode="out-in">
			<LoadingSpinner v-if="loading" key="spinner" />
			<div v-else key="content">
				<transition name="slide-fade">
					<div v-if="error" class="alert alert-danger mb-4" key="error">
						{{ error }}
					</div>
				</transition>

				<div>
					<slot></slot>
				</div>
			</div>
		</transition>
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

<style scoped>
/* fade for spinner switch */
.fade-enter-active,
.fade-leave-active {
	transition: opacity 0.25s ease;
}
.fade-enter-from,
.fade-leave-to {
	opacity: 0;
}

/* slide + fade for error alert */
.slide-fade-enter-active,
.slide-fade-leave-active {
	transition: all 0.25s ease;
}
.slide-fade-enter-from {
	opacity: 0;
	transform: translateY(-10px);
}
.slide-fade-leave-to {
	opacity: 0;
	transform: translateY(-10px);
}
</style>
