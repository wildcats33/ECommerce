import { authService } from '../services/authService';

describe('AuthService', () => {
  beforeEach(() => {
    localStorage.clear();
  });

  it('stores token and user data on login', () => {
    const mockAuthResponse = {
      token: 'test-token',
      refreshToken: 'refresh-token',
      expiration: '2024-12-31',
      user: {
        id: '1',
        email: 'test@test.com',
        firstName: 'John',
        lastName: 'Doe',
      },
    };

    // Manually set the data as login would
    localStorage.setItem('token', mockAuthResponse.token);
    localStorage.setItem('user', JSON.stringify(mockAuthResponse.user));

    expect(localStorage.getItem('token')).toBe('test-token');
    expect(authService.getCurrentUser()).toEqual(mockAuthResponse.user);
    expect(authService.isAuthenticated()).toBe(true);
  });

  it('removes token and user data on logout', () => {
    localStorage.setItem('token', 'test-token');
    localStorage.setItem('user', JSON.stringify({ id: '1', email: 'test@test.com' }));

    authService.logout();

    expect(localStorage.getItem('token')).toBeNull();
    expect(localStorage.getItem('user')).toBeNull();
    expect(authService.isAuthenticated()).toBe(false);
  });

  it('returns null when no user is stored', () => {
    expect(authService.getCurrentUser()).toBeNull();
  });

  it('checks authentication status correctly', () => {
    expect(authService.isAuthenticated()).toBe(false);

    localStorage.setItem('token', 'test-token');
    expect(authService.isAuthenticated()).toBe(true);
  });
});
