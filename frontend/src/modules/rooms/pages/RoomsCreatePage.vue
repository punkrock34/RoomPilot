<template>
	<BasePage title="Add Room" :loading="false" :error="error">
		<form class="card shadow-sm p-4 mx-auto" style="max-width: 500px" @submit.prevent="create">
			<div class="mb-3">
				<label class="form-label fw-bold">Name</label>
				<input v-model="name" type="text" class="form-control" required />
			</div>

			<div class="mb-3">
				<label class="form-label fw-bold">Capacity</label>
				<input v-model.number="capacity" type="number" class="form-control" required />
			</div>

			<div class="text-end">
				<button class="btn btn-success" type="submit">Create</button>
				<a href="/rooms" class="btn btn-secondary ms-2">Cancel</a>
			</div>
		</form>
	</BasePage>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import BasePage from '../../../ui/layout/BasePage.vue';
import { roomService } from '../../../services/RoomService';
import { getErrorMessage } from '../../../utils/errors';

const name = ref('');
const capacity = ref<number | null>(null);
const error = ref('');

async function create() {
	try {
		await roomService.create({
			name: name.value,
			capacity: capacity.value ?? 0,
		});
		globalThis.window.location.href = '/rooms';
	} catch (err: unknown) {
		error.value = getErrorMessage(err);
	}
}
</script>
