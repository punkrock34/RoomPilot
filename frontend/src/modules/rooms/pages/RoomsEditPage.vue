<template>
	<BasePage title="Edit Room" :loading="loading" :error="error">
		<form
			v-if="room"
			class="card shadow-sm p-4 mx-auto"
			style="max-width: 500px"
			@submit.prevent="save"
		>
			<div class="mb-3">
				<label class="form-label fw-bold">Name</label>
				<input v-model="room.name" type="text" class="form-control" required />
			</div>

			<div class="mb-3">
				<label class="form-label fw-bold">Capacity</label>
				<input v-model.number="room.capacity" type="number" class="form-control" required />
			</div>

			<div class="text-end">
				<button class="btn btn-primary" type="submit">Save</button>
				<a href="/rooms" class="btn btn-secondary ms-2">Cancel</a>
			</div>
		</form>
	</BasePage>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue';
import BasePage from '../../../ui/layout/BasePage.vue';
import { roomService } from '../../../services/RoomService';
import { getErrorMessage } from '../../../utils/errors';
import type { Room } from '../../../types/models';

const room = ref<Room | null>(null);
const loading = ref(true);
const error = ref('');

const id = Number(globalThis.window.location.pathname.split('/').at(-1));

async function load() {
	try {
		room.value = await roomService.getById(id);
	} catch (err: unknown) {
		error.value = getErrorMessage(err);
	} finally {
		loading.value = false;
	}
}

async function save() {
	if (!room.value) return;
	try {
		await roomService.update(id, room.value);
		globalThis.window.location.href = '/rooms';
	} catch (err: unknown) {
		error.value = getErrorMessage(err);
	}
}

onMounted(load);
</script>
