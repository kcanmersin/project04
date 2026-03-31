import React, { createContext, useContext, useReducer, useEffect } from 'react';
import * as SecureStore from 'expo-secure-store';
import { authAPI, storeTokens, clearTokens, getStoredTokens, userAPI } from '../services/api';

const AuthContext = createContext(null);

const initialState = {
  user: null,
  isAuthenticated: false,
  isLoading: true,
};

function authReducer(state, action) {
  switch (action.type) {
    case 'SET_LOADING':
      return { ...state, isLoading: action.payload };
    case 'LOGIN':
      return {
        ...state,
        user: action.payload.user,
        isAuthenticated: true,
        isLoading: false,
      };
    case 'LOGOUT':
      return {
        ...state,
        user: null,
        isAuthenticated: false,
        isLoading: false,
      };
    case 'UPDATE_USER':
      return {
        ...state,
        user: { ...state.user, ...action.payload },
      };
    default:
      return state;
  }
}

export function AuthProvider({ children }) {
  const [state, dispatch] = useReducer(authReducer, initialState);

  useEffect(() => {
    bootstrapAuth();
  }, []);

  const bootstrapAuth = async () => {
    try {
      const { accessToken } = await getStoredTokens();
      if (accessToken) {
        const userJson = await SecureStore.getItemAsync('user');
        if (userJson) {
          const user = JSON.parse(userJson);
          dispatch({ type: 'LOGIN', payload: { user } });
          return;
        }
        try {
          const res = await userAPI.getMe();
          const user = res.data.data;
          await SecureStore.setItemAsync('user', JSON.stringify(user));
          dispatch({ type: 'LOGIN', payload: { user } });
          return;
        } catch {
          await clearTokens();
        }
      }
    } catch (e) {
      console.log('Bootstrap auth error:', e);
    }
    dispatch({ type: 'SET_LOADING', payload: false });
  };

  const login = async (email, password) => {
    const res = await authAPI.login(email, password);
    const data = res.data.data;
    await storeTokens(data.accessToken, data.refreshToken);
    await SecureStore.setItemAsync('user', JSON.stringify(data.user));
    dispatch({ type: 'LOGIN', payload: { user: data.user } });
    return data;
  };

  const register = async (email, fullName, password, confirmPassword) => {
    const res = await authAPI.register(email, fullName, password, confirmPassword);
    const data = res.data.data;
    await storeTokens(data.accessToken, data.refreshToken);
    await SecureStore.setItemAsync('user', JSON.stringify(data.user));
    dispatch({ type: 'LOGIN', payload: { user: data.user } });
    return data;
  };

  const logout = async () => {
    try {
      await authAPI.logout();
    } catch { /* ignore */ }
    await clearTokens();
    dispatch({ type: 'LOGOUT' });
  };

  const updateUser = async (userData) => {
    const newUser = { ...state.user, ...userData };
    dispatch({ type: 'UPDATE_USER', payload: userData });
    await SecureStore.setItemAsync('user', JSON.stringify(newUser));
  };

  return (
    <AuthContext.Provider
      value={{
        ...state,
        login,
        register,
        logout,
        updateUser,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};
