# Loan Management System

A modern React TypeScript application for managing loan applications built with Vite.

## Tech Stack

- **React 19** with TypeScript
- **Vite** for build tooling
- **Tailwind CSS** for styling
- **shadcn/ui** for UI components
- **Redux Toolkit** for state management
- **Zustand** for lightweight state management
- **React Toastify** for notifications
- **ESLint** for code linting

## Features

- Loan application form
- Loan list with status tracking
- Redux and Zustand state management examples
- Responsive design with Tailwind CSS
- Modern UI components with shadcn/ui
- Toast notifications

## Getting Started

1. Install dependencies:
```bash
npm install
```

2. Start the development server:
```bash
npm run dev
```

3. Build for production:
```bash
npm run build
```

## Project Structure

```
src/
├── components/          # React components
│   ├── ui/             # shadcn/ui components
│   ├── LoanForm.tsx    # Loan application form
│   ├── LoanList.tsx    # Loan list display
│   └── ZustandExample.tsx # Zustand usage example
├── store/              # State management
│   ├── redux/          # Redux store and slices
│   └── zustand/        # Zustand stores
├── types/              # TypeScript type definitions
├── lib/                # Utility functions
└── pages/              # Page components
```

## State Management

This project demonstrates both Redux Toolkit and Zustand for state management:

- **Redux Toolkit**: Used for the main loan management functionality
- **Zustand**: Shown as an alternative lightweight state management solution

## Available Scripts

- `npm run dev` - Start development server
- `npm run build` - Build for production
- `npm run lint` - Run ESLint
- `npm run preview` - Preview production build