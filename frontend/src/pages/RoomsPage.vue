<template>
	<BasePage title="Room Management" :loading="loading" :error="error">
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
						<label class="form-label fw-bold">Name</label>
						<input v-model="name" class="form-control" placeholder="Enter room name" />
					</div>

					<div class="col-md-4">
						<label class="form-label fw-bold">Capacity</label>
						<input
							v-model.number="capacity"
							type="number"
							class="form-control"
							placeholder="Enter capacity"
						/>
					</div>

					<div class="col-md-4">
						<label class="form-label fw-bold">Price per Night</label>
						<input
							v-model.number="pricePerNight"
							type="number"
							class="form-control"
							placeholder="Enter price"
						/>
					</div>

					<div class="col-12 text-end mt-3">
						<button
							class="btn btn-primary"
							@click="editingId ? updateRoom() : createRoom()"
						>
							<i class="bi bi-save"></i>
							{{ editingId ? 'Save Changes' : 'Add Room' }}
						</button>
						<button v-if="editingId" class="btn btn-secondary ms-2" @click="cancelEdit">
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
							<th>Capacity</th>
							<th>Price / Night</th>
							<th>Actions</th>
						</tr>
					</thead>
					<tbody>
						<tr v-for="room in rooms" :key="room.id">
							<td>{{ room.id }}</td>
							<td>{{ room.name }}</td>
							<td>{{ room.capacity }}</td>
							<td>{{ room.pricePerNight }} €</td>
							<td>
								<button class="btn btn-warning btn-sm me-2" @click="editRoom(room)">
									Edit
								</button>
								<button class="btn btn-danger btn-sm" @click="deleteRoom(room.id)">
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
import { handleApiResponse } from '../logic/http';
import BasePage from '../components/layout/BasePage.vue';
import Alert from '../components/ui/Alert.vue';
import type { Room } from '../models/Room';
import { getErrorMessage } from '../logic/errors';

const apiUrl = '/api/rooms';
const name = ref('');
const capacity = ref<number | null>(null);
const pricePerNight = ref<number | null>(null);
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

async function fetchRooms(): Promise<Room[]> {
	const res = await fetch(apiUrl);
	return handleApiResponse(res);
}

const { loading, data, error, load } = usePageLoader(fetchRooms);
const rooms = data;

async function createRoom() {
	if (!name.value.trim() || !capacity.value || !pricePerNight.value)
		return showAlert('warning', 'Please fill all fields.');

	try {
		await handleApiResponse(
			await fetch(apiUrl, {
				method: 'POST',
				headers: { 'Content-Type': 'application/json' },
				body: JSON.stringify({
					name: name.value,
					capacity: capacity.value,
					pricePerNight: pricePerNight.value,
				}),
			}),
		);

		resetForm();
		await load();
		showAlert('success', 'Room created successfully!');
	} catch (err: unknown) {
		showAlert('error', getErrorMessage(err));
	}
}

function editRoom(room: Room) {
	name.value = room.name;
	capacity.value = room.capacity;
	pricePerNight.value = room.pricePerNight;
	editingId.value = room.id;
}

async function updateRoom() {
	if (!editingId.value) return;

	try {
		await handleApiResponse(
			await fetch(`${apiUrl}/${editingId.value}`, {
				method: 'PUT',
				headers: { 'Content-Type': 'application/json' },
				body: JSON.stringify({
					name: name.value,
					capacity: capacity.value,
					pricePerNight: pricePerNight.value,
				}),
			}),
		);

		resetForm();
		await load();
		showAlert('success', 'Room updated successfully!');
	} catch (err: unknown) {
		showAlert('error', getErrorMessage(err));
	}
}

async function deleteRoom(id: number) {
	if (!confirm('Delete this room?')) return;

	try {
		await handleApiResponse(await fetch(`${apiUrl}/${id}`, { method: 'DELETE' }));
		await load();
		showAlert('success', 'Room deleted.');
	} catch (err) {
		showAlert('error', getErrorMessage(err));
	}
}

function cancelEdit() {
	resetForm();
}

function resetForm() {
	name.value = '';
	capacity.value = null;
	pricePerNight.value = null;
	editingId.value = null;
}

onMounted(load);
</script>
