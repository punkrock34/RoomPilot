<template>
	<BasePage title="User Management" :loading="loading" :error="error">
		<Alert
			v-if="alert.visible"
			:type="alert.type"
			:message="alert.message"
			:visible="alert.visible"
			@close="alert.visible = false"
		/>

		<div class="card shadow-sm">
			<div class="card-body">
				<!-- Form -->
				<div class="row g-2 align-items-end mb-4">
					<div class="col-md-4">
						<label fo="name" class="form-label fw-bold">Name</label>
						<input
							name="name"
							id="name"
							v-model="name"
							class="form-control"
							placeholder="Enter name"
						/>
					</div>
					<div class="col-md-5">
						<label class="form-label fw-bold">Email</label>
						<input v-model="email" class="form-control" placeholder="Enter email" />
					</div>
					<div class="col-md-3 text-end">
						<button
							class="btn btn-primary mt-3"
							@click="editingId ? updateUser() : createUser()"
						>
							<i class="bi bi-save"></i>
							{{ editingId ? 'Save Changes' : 'Add User' }}
						</button>
						<button
							v-if="editingId"
							class="btn btn-secondary mt-3 ms-2"
							@click="cancelEdit"
						>
							Cancel
						</button>
					</div>
				</div>

				<!-- Table -->
				<table class="table table-striped table-hover align-middle">
					<thead>
						<tr>
							<th>#</th>
							<th>Name</th>
							<th>Email</th>
							<th>Actions</th>
						</tr>
					</thead>
					<tbody>
						<tr v-for="user in users" :key="user.id">
							<td>{{ user.id }}</td>
							<td>{{ user.name }}</td>
							<td>{{ user.email }}</td>
							<td>
								<button class="btn btn-warning btn-sm me-2" @click="editUser(user)">
									Edit
								</button>
								<button class="btn btn-danger btn-sm" @click="deleteUser(user.id)">
									Delete
								</button>
							</td>
						</tr>
					</tbody>
				</table>
			</div>
		</div>
	</BasePage>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { usePageLoader } from '../logic/usePageLoader';
import BasePage from '../components/layout/BasePage.vue';
import Alert from '../components/ui/Alert.vue';
import { handleApiResponse } from '../logic/http';
import type { User } from '../models/User';
import { getErrorMessage } from '../logic/errors';

const apiUrl = '/api/users';
const name = ref('');
const email = ref('');
const editingId = ref<number | null>(null);

const alert = ref({
	visible: false,
	type: 'info' as 'success' | 'error' | 'info' | 'warning',
	message: '',
});

function showAlert(type: 'success' | 'error' | 'info' | 'warning', message: string) {
	alert.value = { visible: true, type, message };
	setTimeout(() => (alert.value.visible = false), 3000);
}

async function fetchUsers(): Promise<User[]> {
	const res = await fetch(apiUrl);
	return handleApiResponse(res);
}

const { loading, data, error, load } = usePageLoader(fetchUsers);
const users = data;

async function createUser() {
	if (!name.value.trim() || !email.value.trim())
		return showAlert('warning', 'Please fill all fields.');

	try {
		await handleApiResponse(
			await fetch(apiUrl, {
				method: 'POST',
				headers: { 'Content-Type': 'application/json' },
				body: JSON.stringify({ name: name.value, email: email.value }),
			}),
		);

		resetForm();
		await load();
		showAlert('success', 'User created successfully!');
	} catch (err: unknown) {
		showAlert('error', getErrorMessage(err));
	}
}

function editUser(user: User) {
	name.value = user.name;
	email.value = user.email;
	editingId.value = user.id;
}

async function updateUser() {
	if (!editingId.value) return;

	try {
		await handleApiResponse(
			await fetch(`${apiUrl}/${editingId.value}`, {
				method: 'PUT',
				headers: { 'Content-Type': 'application/json' },
				body: JSON.stringify({ name: name.value, email: email.value }),
			}),
		);

		resetForm();
		await load();
		showAlert('success', 'User updated successfully!');
	} catch (err: unknown) {
		showAlert('error', getErrorMessage(err));
	}
}

async function deleteUser(id: number) {
	if (!confirm('Delete this user?')) return;

	try {
		await handleApiResponse(await fetch(`${apiUrl}/${id}`, { method: 'DELETE' }));
		await load();
		showAlert('success', 'User deleted successfully.');
	} catch (err: unknown) {
		showAlert('error', getErrorMessage(err));
	}
}

function cancelEdit() {
	resetForm();
}

function resetForm() {
	name.value = '';
	email.value = '';
	editingId.value = null;
}

onMounted(load);
</script>
