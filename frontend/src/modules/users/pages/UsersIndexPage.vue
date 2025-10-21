<template>
	<BasePage title="Users" :loading="loading" :error="error">
		<Alert
			v-if="alert.visible"
			:type="alert.type"
			:message="alert.message"
			:visible="alert.visible"
			@close="alert.visible = false"
		/>

		<div class="d-flex justify-content-end mb-3">
			<a href="/users/create" class="btn btn-primary">
				<i class="bi bi-plus-circle me-1"></i> Add User
			</a>
		</div>

		<table class="table table-striped table-hover align-middle">
			<thead>
				<tr>
					<th>#</th>
					<th>Name</th>
					<th>Email</th>
					<th>Role</th>
					<th class="text-end">Actions</th>
				</tr>
			</thead>
			<tbody>
				<tr v-for="u in users" :key="u.id">
					<td>{{ u.id }}</td>
					<td>{{ u.name }}</td>
					<td>{{ u.email }}</td>
					<td>{{ u.role }}</td>
					<td class="text-end">
						<a :href="`/users/details/${u.id}`" class="btn btn-sm btn-info me-2">
							View
						</a>
						<a :href="`/users/edit/${u.id}`" class="btn btn-sm btn-warning me-2">
							Edit
						</a>
						<button
							class="btn btn-sm btn-danger"
							@click="openDeleteModal(u.id, u.name)"
						>
							Delete
						</button>
					</td>
				</tr>
				<tr v-if="users.length === 0">
					<td colspan="5" class="text-center text-muted py-3">No users found.</td>
				</tr>
			</tbody>
		</table>

		<DeleteConfirmModal
			:visible="deleteModal.visible"
			:message="`Are you sure you want to delete user ${deleteModal.name}?`"
			@confirm="deleteUser"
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
import { userService } from '../../../services/UserService';
import { getErrorMessage } from '../../../utils/errors';
import type { User } from '../../../types/models';

const users = ref<User[]>([]);
const deleteModal = ref({ visible: false, id: 0, name: '' });
const alert = ref({
	visible: false,
	type: 'info' as 'success' | 'error' | 'info' | 'warning',
	message: '',
});

const showAlert = (type: 'success' | 'error' | 'info' | 'warning', message: string) => {
	alert.value = { visible: true, type, message };
	setTimeout(() => (alert.value.visible = false), 3000);
};

async function fetchUsers(): Promise<User[]> {
	return await userService.getAll();
}

const { loading, data, error, load } = usePageLoader(fetchUsers);

function openDeleteModal(id: number, name: string) {
	deleteModal.value = { visible: true, id, name };
}
function closeDeleteModal() {
	deleteModal.value = { visible: false, id: 0, name: '' };
}

async function deleteUser() {
	try {
		await userService.delete(deleteModal.value.id);
		users.value = users.value.filter((u) => u.id !== deleteModal.value.id);
		showAlert('success', 'User deleted.');
		await load();
	} catch (err: unknown) {
		showAlert('error', getErrorMessage(err));
	} finally {
		closeDeleteModal();
	}
}

onMounted(async () => {
	await load();
	if (data.value) users.value = data.value;
});
</script>
