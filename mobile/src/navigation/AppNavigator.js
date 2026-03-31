import React, { useState, useEffect } from 'react';
import { ActivityIndicator, View } from 'react-native';
import { NavigationContainer } from '@react-navigation/native';
import { createNativeStackNavigator } from '@react-navigation/native-stack';
import { useAuth } from '../contexts/AuthContext';
import { petAPI, coupleAPI } from '../services/api';
import LoginScreen from '../screens/LoginScreen';
import RegisterScreen from '../screens/RegisterScreen';
import CoupleSetupScreen from '../screens/CoupleSetupScreen';
import PetSelectionScreen from '../screens/PetSelectionScreen';
import PetHomeScreen from '../screens/PetHomeScreen';
import { C } from '../theme';

const Stack = createNativeStackNavigator();

function AuthenticatedNavigator() {
  const [initialRoute, setInitialRoute] = useState(null);

  useEffect(() => {
    checkState();
  }, []);

  const checkState = async () => {
    try {
      const petRes = await petAPI.getMyPet();
      if (petRes.data.data != null) {
        setInitialRoute('PetHome');
        return;
      }

      // Hayvani yok - cifti var mi? (belki esinin hayvani var)
      const coupleRes = await coupleAPI.getMyCouple();
      if (coupleRes.data.data != null) {
        // Cifti var ama hayvani yok → hayvan secimi
        setInitialRoute('PetSelection');
      } else {
        // Ne cifti ne hayvani var → setup ekrani
        setInitialRoute('CoupleSetup');
      }
    } catch {
      setInitialRoute('CoupleSetup');
    }
  };

  if (initialRoute === null) {
    return (
      <View style={{ flex: 1, justifyContent: 'center', alignItems: 'center', backgroundColor: C.bg }}>
        <ActivityIndicator size="large" color={C.primary} />
      </View>
    );
  }

  return (
    <Stack.Navigator screenOptions={{ headerShown: false }} initialRouteName={initialRoute}>
      <Stack.Screen name="CoupleSetup" component={CoupleSetupScreen} />
      <Stack.Screen name="PetSelection" component={PetSelectionScreen} />
      <Stack.Screen name="PetHome" component={PetHomeScreen} />
    </Stack.Navigator>
  );
}

export default function AppNavigator() {
  const { isAuthenticated, isLoading } = useAuth();

  if (isLoading) {
    return (
      <View style={{ flex: 1, justifyContent: 'center', alignItems: 'center', backgroundColor: C.bg }}>
        <ActivityIndicator size="large" color={C.primary} />
      </View>
    );
  }

  return (
    <NavigationContainer>
      <Stack.Navigator screenOptions={{ headerShown: false }}>
        {isAuthenticated ? (
          <Stack.Screen name="Main" component={AuthenticatedNavigator} />
        ) : (
          <>
            <Stack.Screen name="Login" component={LoginScreen} />
            <Stack.Screen name="Register" component={RegisterScreen} />
          </>
        )}
      </Stack.Navigator>
    </NavigationContainer>
  );
}
