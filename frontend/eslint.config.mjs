import js from '@eslint/js';
import tsPlugin from '@typescript-eslint/eslint-plugin';
import tsParser from '@typescript-eslint/parser';
import vuePlugin from 'eslint-plugin-vue';
import vueParser from 'vue-eslint-parser';
import prettierConfig from 'eslint-config-prettier';
import globals from 'globals';

export default [
	{
		ignores: ['node_modules', 'dist', 'wwwroot', 'assets'],
	},
	{
		files: ['**/*.{ts,vue}'],
		languageOptions: {
			parser: vueParser,
			parserOptions: {
				parser: tsParser,
				ecmaVersion: 'latest',
				sourceType: 'module',
				extraFileExtensions: ['.vue'],
			},
			globals: {
				...globals.browser,
				...globals.es2021,
			},
		},
		plugins: {
			'@typescript-eslint': tsPlugin,
			vue: vuePlugin,
		},
		rules: {
			...js.configs.recommended.rules,
			...vuePlugin.configs['vue3-recommended']?.rules,
			...tsPlugin.configs.recommended?.rules,
			'vue/multi-word-component-names': 'off',
			'@typescript-eslint/no-unused-vars': ['warn', { argsIgnorePattern: '^_' }],
		},
	},
	{
		files: ['vite.config.{js,ts}'],
		languageOptions: {
			globals: {
				require: 'readonly',
				module: 'readonly',
				__dirname: 'readonly',
				process: 'readonly',
				...globals.node,
			},
		},
	},
	{
		files: ['src/**/*.ts'],
		languageOptions: {
			globals: {
				...globals.browser,
				fetch: 'readonly',
				Request: 'readonly',
				RequestInit: 'readonly',
				Response: 'readonly',
			},
		},
	},
	prettierConfig,
];
