<template>
	<div
		class="modal fade show"
		tabindex="-1"
		style="display: block; background-color: rgba(0, 0, 0, 0.5)"
		v-if="visible"
	>
		<div class="modal-dialog modal-dialog-centered">
			<div class="modal-content border-0 shadow">
				<div class="modal-header bg-danger text-white">
					<h5 class="modal-title fw-semibold">
						<i class="bi bi-exclamation-triangle-fill me-2"></i>
						Confirm Deletion
					</h5>
					<button type="button" class="btn-close btn-close-white" @click="cancel" />
				</div>

				<div class="modal-body">
					<p class="mb-0">
						{{ message || 'Are you sure you want to delete this item?' }}
					</p>
				</div>

				<div class="modal-footer border-0">
					<button type="button" class="btn btn-secondary" @click="cancel">Cancel</button>
					<button type="button" class="btn btn-danger" @click="confirm">Delete</button>
				</div>
			</div>
		</div>
	</div>
</template>

<script setup lang="ts">
defineProps<{
	visible: boolean;
	message?: string;
}>();

const emit = defineEmits(['confirm', 'cancel']);

function confirm() {
	emit('confirm');
}

function cancel() {
	emit('cancel');
}
</script>

<style scoped>
.modal {
	animation: fadeIn 0.2s ease-in-out;
}
@keyframes fadeIn {
	from {
		opacity: 0;
	}
	to {
		opacity: 1;
	}
}
</style>
