/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./NexStoreIndustrial.Server/Pages/**/*.{razor,cshtml}",
    "./NexStoreIndustrial.Server/Shared/**/*.razor",
    "./NexStoreIndustrial.Server/Components/**/*.razor",
    "./NexStoreIndustrial.Server/Layout/**/*.razor",
    "./NexStoreIndustrial.Server/App.razor"
  ],
  theme: {
    extend: {},
  },
  plugins: [],
  darkMode: 'class'
}