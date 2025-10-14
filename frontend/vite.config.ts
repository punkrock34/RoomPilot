import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';
import path from 'path';

export default defineConfig({
	plugins: [vue()],
	root: './src',
	build: {
		outDir: '../../wwwroot/assets',
		emptyOutDir: true,
		manifest: true,
		rollupOptions: {
			input: path.resolve(__dirname, 'src/main.ts'),
		},
	},
	server: {
		port: 5173,
		strictPort: true,
	},
});
