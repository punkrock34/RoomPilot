<template>
	<BasePage title="User Details" :loading="loading" :error="error">
		<div v-if="user" class="card shadow-sm p-4 mx-auto" style="max-width: 500px">
			<h5 class="fw-bold mb-3">{{ user.name }}</h5>
			<p><strong>Email:</strong> {{ user.email }}</p>
			<p><strong>Role:</strong> {{ user.role }}</p>
			<div class="text-end">
				<a :href="`/users/edit/${user.id}`" class="btn btn-warning me-2">Edit</a>
				<a href="/users" class="btn btn-secondary">Back</a>
			</div>
		</div>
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

onMounted(load);
</script>
