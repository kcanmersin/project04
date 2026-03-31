import React from 'react';
import { View, Text, TouchableOpacity, StyleSheet } from 'react-native';
import { LinearGradient } from 'expo-linear-gradient';
import { useAuth } from '../contexts/AuthContext';
import { C, S, R, T, Shadow } from '../theme';

export default function HomeScreen() {
  const { user, logout } = useAuth();

  return (
    <LinearGradient colors={C.gradBg} style={styles.container}>
      <View style={styles.content}>
        <Text style={styles.welcome}>Hosgeldin</Text>
        <Text style={styles.name}>{user?.fullName || user?.email}</Text>

        <TouchableOpacity style={styles.logoutBtn} onPress={logout} activeOpacity={0.85}>
          <LinearGradient
            colors={C.gradPrimaryWarm}
            start={{ x: 0, y: 0 }}
            end={{ x: 1, y: 0 }}
            style={styles.logoutBtnGradient}
          >
            <Text style={styles.logoutBtnText}>Cikis Yap</Text>
          </LinearGradient>
        </TouchableOpacity>
      </View>
    </LinearGradient>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  content: { flex: 1, justifyContent: 'center', alignItems: 'center', paddingHorizontal: S.xxl },
  welcome: { ...T.h2, color: C.textSecondary },
  name: { ...T.hero, color: C.text, marginTop: S.sm, textAlign: 'center' },
  logoutBtn: {
    borderRadius: R.md, overflow: 'hidden', marginTop: S.xxxl, width: '100%',
    ...Shadow.glow(C.primary),
  },
  logoutBtnGradient: { paddingVertical: S.base + 2, alignItems: 'center', justifyContent: 'center' },
  logoutBtnText: { ...T.button, color: '#fff' },
});
