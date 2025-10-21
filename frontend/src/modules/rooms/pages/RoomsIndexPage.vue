<template>
	<BasePage title="Rooms" :loading="loading" :error="error">
		<Alert
			v-if="alert.visible"
			:type="alert.type"
			:message="alert.message"
			:visible="alert.visible"
			@close="alert.visible = false"
		/>

		<div v-if="isAdmin" class="d-flex justify-content-end mb-3">
			<a href="/rooms/create" class="btn btn-primary">
				<i class="bi bi-plus-circle me-1"></i> Add Room
			</a>
		</div>

		<table class="table table-striped table-hover align-middle">
			<thead>
				<tr>
					<th>#</th>
					<th>Name</th>
					<th>Capacity</th>
					<th class="text-end">Actions</th>
				</tr>
			</thead>
			<tbody>
				<tr v-for="room in rooms" :key="room.id">
					<td>{{ room.id }}</td>
					<td>{{ room.name }}</td>
					<td>{{ room.capacity }}</td>
					<td class="text-end">
						<a :href="`/rooms/details/${room.id}`" class="btn btn-sm btn-info me-2">
							View
						</a>
						<a
							v-if="isAdmin"
							:href="`/rooms/edit/${room.id}`"
							class="btn btn-sm btn-warning me-2"
							>Edit</a
						>
						<button
							v-if="isAdmin"
							class="btn btn-sm btn-danger"
							@click="openDeleteModal(room.id, room.name)"
						>
							Delete
						</button>
					</td>
				</tr>

				<tr v-if="rooms.length === 0">
					<td :colspan="isAdmin ? 5 : 4" class="text-center text-muted py-3">
						No rooms found.
					</td>
				</tr>
			</tbody>
		</table>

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
import Alert from '../../../ui/feedback/Alert.vue';
import DeleteConfirmModal from '../../../ui/feedback/DeleteConfirmModal.vue';
import { usePageLoader } from '../../../composables/usePageLoader';
import { roomService } from '../../../services/RoomService';
import { authService } from '../../../services/AuthService';
import { getErrorMessage } from '../../../utils/errors';
import type { Room } from '../../../types/models';

const rooms = ref<Room[]>([]);
const deleteModal = ref({ visible: false, id: 0, name: '' });
const alert = ref({
	visible: false,
	type: 'info' as 'success' | 'error' | 'info' | 'warning',
	message: '',
});
const isAdmin = ref(false);

const showAlert = (type: 'success' | 'error' | 'info' | 'warning', message: string) => {
	alert.value = { visible: true, type, message };
	setTimeout(() => (alert.value.visible = false), 3000);
};

async function fetchRooms(): Promise<Room[]> {
	return await roomService.getAll();
}

const { loading, data, error, load } = usePageLoader(fetchRooms);

async function fetchUserRole() {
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
		rooms.value = rooms.value.filter((r) => r.id !== deleteModal.value.id);
		showAlert('success', 'Room deleted.');
		await load();
	} catch (err: unknown) {
		showAlert('error', getErrorMessage(err));
	} finally {
		closeDeleteModal();
	}
}

onMounted(async () => {
	await fetchUserRole();
	await load();
	if (data.value) rooms.value = data.value;
});
</script>
