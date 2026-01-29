import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '../../test/testUtils';
import { ErrorMessage } from './ErrorMessage';

describe('ErrorMessage', () => {
  it('renders the error message', () => {
    render(<ErrorMessage message="Test error message" />);
    expect(screen.getByText('Test error message')).toBeInTheDocument();
  });

  it('renders dismiss button when onDismiss is provided', () => {
    const onDismiss = vi.fn();
    render(<ErrorMessage message="Test error" onDismiss={onDismiss} />);
    
    const dismissButton = screen.getByLabelText('Dismiss error');
    expect(dismissButton).toBeInTheDocument();
  });

  it('does not render dismiss button when onDismiss is not provided', () => {
    render(<ErrorMessage message="Test error" />);
    expect(screen.queryByLabelText('Dismiss error')).not.toBeInTheDocument();
  });

  it('calls onDismiss when dismiss button is clicked', async () => {
    const onDismiss = vi.fn();
    const userEvent = (await import('@testing-library/user-event')).default.setup();
    
    render(<ErrorMessage message="Test error" onDismiss={onDismiss} />);
    
    const dismissButton = screen.getByLabelText('Dismiss error');
    await userEvent.click(dismissButton);
    
    expect(onDismiss).toHaveBeenCalledTimes(1);
  });
});
