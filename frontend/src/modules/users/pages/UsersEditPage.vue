<template>
	<BasePage title="Edit User" :loading="loading" :error="error">
		<form
			v-if="user"
			class="card shadow-sm p-4 mx-auto"
			style="max-width: 500px"
			@submit.prevent="save"
		>
			<div class="mb-3">
				<label class="form-label fw-bold">Name</label>
				<input v-model="user.name" type="text" class="form-control" required />
			</div>

			<div class="mb-3">
				<label class="form-label fw-bold">Email</label>
				<input v-model="user.email" type="email" class="form-control" required />
			</div>

			<div class="mb-3">
				<label class="form-label fw-bold">Password</label>
				<input v-model="user.password" type="password" class="form-control" />
			</div>

			<div class="mb-3">
				<label class="form-label fw-bold">Role</label>
				<select v-model="user.role" class="form-select">
					<option value="User">User</option>
					<option value="Admin">Admin</option>
				</select>
			</div>

			<div class="text-end">
				<button class="btn btn-primary" type="submit">Save</button>
				<a href="/users" class="btn btn-secondary ms-2">Cancel</a>
			</div>
		</form>
	</BasePage>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue';
import BasePage from '../../../ui/layout/BasePage.vue';
import { userService } from '../../../services/UserService';
import { getErrorMessage } from '../../../utils/errors';
import type { User } from '../../../types/models';

const user = ref<User | null>(null);
const loading = ref(true);
const error = ref('');

const pathParts = globalThis.window.location.pathname.split('/');
const userId = Number(pathParts.at(-1));

async function load() {
	try {
		user.value = await userService.getById(userId);
	} catch (err: unknown) {
		error.value = getErrorMessage(err);
	} finally {
		loading.value = false;
	}
}

async function save() {
	if (!user.value) return;
	try {
		await userService.update(userId, user.value);
		globalThis.window.location.href = '/users';
	} catch (err: unknown) {
		error.value = getErrorMessage(err);
	}
}

onMounted(load);
</script>
