<template>
	<BasePage title="Room Details" :loading="loading" :error="error">
		<div v-if="room" class="card shadow-sm p-4 mx-auto" style="max-width: 500px">
			<h5 class="fw-bold mb-3">{{ room.name }}</h5>
			<p><strong>Capacity:</strong> {{ room.capacity }}</p>

			<div class="text-end">
				<a href="/rooms" class="btn btn-secondary me-2">Back</a>
				<a v-if="isAdmin" :href="`/rooms/edit/${room.id}`" class="btn btn-warning me-2"
					>Edit</a
				>
				<button
					v-if="isAdmin"
					class="btn btn-danger"
					@click="openDeleteModal(room.id, room.name)"
				>
					Delete
				</button>
			</div>
		</div>

		<DeleteConfirmModal
			:visible="deleteModal.visible"
			:message="`Are you sure you want to delete room ${deleteModal.name}?`"
			@confirm="deleteRoom"
			@cancel="closeDeleteModal"
		/>
	</BasePage>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue';
import BasePage from '../../../ui/layout/BasePage.vue';
import DeleteConfirmModal from '../../../ui/feedback/DeleteConfirmModal.vue';
import { roomService } from '../../../services/RoomService';
import { authService } from '../../../services/AuthService';
import { getErrorMessage } from '../../../utils/errors';
import type { Room } from '../../../types/models';

const room = ref<Room | null>(null);
const loading = ref(true);
const error = ref('');
const isAdmin = ref(false);
const deleteModal = ref({ visible: false, id: 0, name: '' });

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

async function fetchRole() {
	try {
		const user = await authService.getCurrentUser();
		isAdmin.value = user?.role === 'Admin';
	} catch {
		isAdmin.value = false;
	}
}

function openDeleteModal(id: number, name: string) {
	deleteModal.value = { visible: true, id, name };
}

function closeDeleteModal() {
	deleteModal.value = { visible: false, id: 0, name: '' };
}

async function deleteRoom() {
	try {
		await roomService.delete(deleteModal.value.id);
		globalThis.window.location.href = '/rooms';
	} catch (err: unknown) {
		error.value = getErrorMessage(err);
	} finally {
		closeDeleteModal();
	}
}

onMounted(async () => {
	await fetchRole();
	await load();
});
</script>
