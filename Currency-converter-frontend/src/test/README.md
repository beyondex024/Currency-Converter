# Frontend Testing Guide

## Setup

The frontend uses **Vitest** for testing with **React Testing Library** for component testing.

### Dependencies
- `vitest` - Test framework
- `@testing-library/react` - React component testing utilities
- `@testing-library/jest-dom` - DOM matchers
- `@testing-library/user-event` - User interaction simulation
- `jsdom` - DOM environment for tests

## Running Tests

### Run all tests
```bash
npm test
```

### Run tests in watch mode
```bash
npm test -- --watch
```

### Run tests with UI
```bash
npm run test:ui
```

### Run tests with coverage
```bash
npm run test:coverage
```

## Test Structure

### Component Tests
- `components/common/ErrorMessage.test.tsx` - Error message component
- `components/common/Pagination.test.tsx` - Pagination component
- `components/conversion/ConversionForm.test.tsx` - Currency conversion form

### Page Tests
- `pages/LoginPage.test.tsx` - Login page and authentication flow

### Hook Tests
- `hooks/useAuth.test.tsx` - Authentication hook

### Integration Tests
- `test/integration/loginFlow.test.tsx` - Complete login flow
- `test/integration/conversionFlow.test.tsx` - Complete conversion flow

## Test Utilities

### `test/setup.ts`
- Configures test environment
- Sets up global mocks (matchMedia, IntersectionObserver)
- Cleans up after each test

### `test/testUtils.tsx`
- Provides `render` function with all providers (Router, QueryClient, ToastProvider)
- Reusable test utilities

## Writing Tests

### Example Component Test
```typescript
import { describe, it, expect } from 'vitest';
import { render, screen } from '../../test/testUtils';
import { MyComponent } from './MyComponent';

describe('MyComponent', () => {
  it('renders correctly', () => {
    render(<MyComponent />);
    expect(screen.getByText('Hello')).toBeInTheDocument();
  });
});
```

### Example Integration Test
```typescript
import { describe, it, expect, vi } from 'vitest';
import { render, screen, waitFor } from '../testUtils';
import userEvent from '@testing-library/user-event';

describe('User Flow', () => {
  it('completes user action', async () => {
    const user = userEvent.setup();
    render(<MyComponent />);
    
    await user.click(screen.getByRole('button'));
    
    await waitFor(() => {
      expect(screen.getByText('Success')).toBeInTheDocument();
    });
  });
});
```

## Coverage

Coverage reports are generated in the `coverage/` directory. The coverage configuration excludes:
- `node_modules/`
- Test files
- Type definitions
- Config files

## Best Practices

1. **Use `testUtils.render`** instead of `@testing-library/react` render for components that need providers
2. **Mock external dependencies** (APIs, services) using `vi.mock()`
3. **Use `userEvent`** for user interactions instead of `fireEvent`
4. **Wait for async operations** using `waitFor`
5. **Clean up** in `beforeEach` or `afterEach` hooks
6. **Test user behavior**, not implementation details

## Troubleshooting

### Error: "Cannot find module"
- Ensure all imports use correct paths relative to the test file
- Check that mocked modules are properly set up

### Error: "act(...) warning"
- Use `waitFor` for async state updates
- Use `userEvent` which handles async automatically

### Tests failing with routing errors
- Ensure components are wrapped with `BrowserRouter` in test utils
- Use `initialEntries` prop when testing routes
