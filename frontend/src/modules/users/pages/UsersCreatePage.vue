<template>
	<BasePage title="Create User" :loading="false" :error="error">
		<form class="card shadow-sm p-4 mx-auto" style="max-width: 500px" @submit.prevent="create">
			<div class="mb-3">
				<label class="form-label fw-bold">Name</label>
				<input v-model="name" type="text" class="form-control" required />
			</div>

			<div class="mb-3">
				<label class="form-label fw-bold">Email</label>
				<input v-model="email" type="email" class="form-control" required />
			</div>

			<div class="mb-3">
				<label class="form-label fw-bold">Password</label>
				<input v-model="password" type="password" class="form-control" required />
			</div>

			<div class="mb-3">
				<label class="form-label fw-bold">Role</label>
				<select v-model="role" class="form-select">
					<option value="User">User</option>
					<option value="Admin">Admin</option>
				</select>
			</div>

			<div class="text-end">
				<button class="btn btn-success" type="submit">Create</button>
				<a href="/users" class="btn btn-secondary ms-2">Cancel</a>
			</div>
		</form>
	</BasePage>
</template>

<script setup lang="ts">
import { ref } from 'vue';
import BasePage from '../../../ui/layout/BasePage.vue';
import { userService } from '../../../services/UserService';
import { getErrorMessage } from '../../../utils/errors';

const name = ref('');
const email = ref('');
const password = ref('');
const role = ref<'User' | 'Admin'>('User');
const error = ref('');

async function create() {
	try {
		await userService.create({
			name: name.value,
			email: email.value,
			password: password.value,
			role: role.value,
		});
		globalThis.window.location.href = '/users';
	} catch (err: unknown) {
		error.value = getErrorMessage(err);
	}
}
</script>
