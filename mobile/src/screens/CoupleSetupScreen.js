import React, { useState, useRef, useEffect } from 'react';
import {
  View,
  Text,
  TouchableOpacity,
  StyleSheet,
  TextInput,
  Alert,
  Animated,
  ActivityIndicator,
  Keyboard,
  KeyboardAvoidingView,
  Platform,
} from 'react-native';
import { LinearGradient } from 'expo-linear-gradient';
import { coupleAPI } from '../services/api';
import { C, S, R, T, Shadow } from '../theme';

export default function CoupleSetupScreen({ navigation }) {
  const [inviteCode, setInviteCode] = useState('');
  const [joining, setJoining] = useState(false);

  const fadeAnim = useRef(new Animated.Value(0)).current;
  const slideAnim = useRef(new Animated.Value(40)).current;

  useEffect(() => {
    Animated.parallel([
      Animated.timing(fadeAnim, { toValue: 1, duration: 700, useNativeDriver: true }),
      Animated.timing(slideAnim, { toValue: 0, duration: 700, useNativeDriver: true }),
    ]).start();
  }, []);

  const handleJoinCouple = async () => {
    if (inviteCode.trim().length !== 6) {
      Alert.alert('Hata', 'Davet kodu 6 haneli olmalidir.');
      return;
    }

    Keyboard.dismiss();
    setJoining(true);
    try {
      await coupleAPI.joinCouple(inviteCode.trim().toUpperCase());
      navigation.replace('PetHome');
    } catch (error) {
      const msg = error.response?.data?.error || 'Gecersiz davet kodu.';
      Alert.alert('Hata', msg);
    } finally {
      setJoining(false);
    }
  };

  const handleSelectPet = () => {
    navigation.navigate('PetSelection');
  };

  return (
    <LinearGradient colors={C.gradBg} style={styles.container}>
      <KeyboardAvoidingView
        style={{ flex: 1 }}
        behavior={Platform.OS === 'ios' ? 'padding' : undefined}
      >
        <Animated.View style={[styles.content, { opacity: fadeAnim, transform: [{ translateY: slideAnim }] }]}>

          {/* Logo & Baslik */}
          <View style={styles.heroSection}>
            <View style={styles.logoCircle}>
              <Text style={styles.logoEmoji}>🐾</Text>
            </View>
            <Text style={styles.title}>PetCare</Text>
            <Text style={styles.subtitle}>Birlikte hayvan bak, birlikte mutlu ol</Text>
          </View>

          {/* Kartlar */}
          <View style={styles.cardsWrapper}>

            {/* Kart 1: Davet Kodu */}
            <View style={styles.card}>
              <View style={styles.cardHeader}>
                <View style={styles.cardIconBg}>
                  <Text style={styles.cardIcon}>💌</Text>
                </View>
                <View style={{ flex: 1 }}>
                  <Text style={styles.cardTitle}>Davet Kodu Gir</Text>
                  <Text style={styles.cardDesc}>Esinin kodunu gir, hayvanina ortak ol</Text>
                </View>
              </View>

              <View style={styles.inputContainer}>
                <TextInput
                  style={styles.codeInput}
                  value={inviteCode}
                  onChangeText={(t) => setInviteCode(t.toUpperCase().replace(/[^A-Z0-9]/g, ''))}
                  placeholder="------"
                  placeholderTextColor={C.textMuted}
                  maxLength={6}
                  autoCapitalize="characters"
                  autoCorrect={false}
                />
              </View>

              <TouchableOpacity
                onPress={handleJoinCouple}
                disabled={joining || inviteCode.length < 6}
                activeOpacity={0.7}
              >
                <LinearGradient
                  colors={inviteCode.length >= 6 ? C.gradPrimary : [C.bgSurface, C.bgSurface]}
                  style={[styles.cardBtn, inviteCode.length < 6 && styles.cardBtnDisabled]}
                >
                  {joining ? (
                    <ActivityIndicator size="small" color="#fff" />
                  ) : (
                    <Text style={[styles.cardBtnText, inviteCode.length < 6 && { color: C.textTertiary }]}>
                      Katil
                    </Text>
                  )}
                </LinearGradient>
              </TouchableOpacity>
            </View>

            {/* Ayirici */}
            <View style={styles.divider}>
              <View style={styles.dividerLine} />
              <Text style={styles.dividerText}>veya</Text>
              <View style={styles.dividerLine} />
            </View>

            {/* Kart 2: Hayvan Sec */}
            <TouchableOpacity onPress={handleSelectPet} activeOpacity={0.8}>
              <LinearGradient
                colors={C.gradPrimaryWarm}
                start={{ x: 0, y: 0 }}
                end={{ x: 1, y: 0 }}
                style={styles.selectCard}
              >
                <View style={styles.selectCardContent}>
                  <View style={styles.selectIconBg}>
                    <Text style={styles.selectIcon}>🐕</Text>
                  </View>
                  <View style={{ flex: 1 }}>
                    <Text style={styles.selectTitle}>Yeni Basla</Text>
                    <Text style={styles.selectDesc}>Hayvanini sec, sonra esini davet et</Text>
                  </View>
                  <Text style={styles.selectArrow}>→</Text>
                </View>
              </LinearGradient>
            </TouchableOpacity>

          </View>
        </Animated.View>
      </KeyboardAvoidingView>
    </LinearGradient>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  content: {
    flex: 1,
    justifyContent: 'center',
    paddingHorizontal: S.xl,
  },

  // Hero
  heroSection: {
    alignItems: 'center',
    marginBottom: S.xxxl,
  },
  logoCircle: {
    width: 80,
    height: 80,
    borderRadius: 40,
    backgroundColor: C.bgSurface,
    borderWidth: 1,
    borderColor: C.borderLight,
    justifyContent: 'center',
    alignItems: 'center',
    marginBottom: S.lg,
  },
  logoEmoji: { fontSize: 40 },
  title: {
    ...T.hero,
    color: C.text,
    textAlign: 'center',
  },
  subtitle: {
    ...T.body,
    color: C.textSecondary,
    textAlign: 'center',
    marginTop: S.xs,
  },

  // Cards wrapper
  cardsWrapper: {
    gap: 0,
  },

  // Card: Davet kodu
  card: {
    backgroundColor: C.bgCard,
    borderWidth: 1,
    borderColor: C.border,
    borderRadius: R.xl,
    padding: S.xl,
  },
  cardHeader: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: S.md,
    marginBottom: S.lg,
  },
  cardIconBg: {
    width: 44,
    height: 44,
    borderRadius: 22,
    backgroundColor: C.bgSurface,
    justifyContent: 'center',
    alignItems: 'center',
  },
  cardIcon: { fontSize: 22 },
  cardTitle: { ...T.h3, color: C.text },
  cardDesc: { ...T.bodySm, color: C.textSecondary, marginTop: 2 },

  // Input
  inputContainer: {
    marginBottom: S.base,
  },
  codeInput: {
    backgroundColor: C.bgInput,
    borderWidth: 1,
    borderColor: C.borderLight,
    borderRadius: R.md,
    paddingHorizontal: S.xl,
    paddingVertical: S.base,
    ...T.h2,
    color: C.text,
    textAlign: 'center',
    letterSpacing: 8,
  },

  // Button
  cardBtn: {
    borderRadius: R.md,
    paddingVertical: S.base,
    alignItems: 'center',
    justifyContent: 'center',
  },
  cardBtnDisabled: {
    borderWidth: 1,
    borderColor: C.border,
  },
  cardBtnText: {
    ...T.button,
    color: '#fff',
  },

  // Divider
  divider: {
    flexDirection: 'row',
    alignItems: 'center',
    marginVertical: S.lg,
    paddingHorizontal: S.xl,
    gap: S.md,
  },
  dividerLine: {
    flex: 1,
    height: 1,
    backgroundColor: C.border,
  },
  dividerText: {
    ...T.label,
    color: C.textTertiary,
  },

  // Select card
  selectCard: {
    borderRadius: R.xl,
    overflow: 'hidden',
    ...Shadow.md,
  },
  selectCardContent: {
    flexDirection: 'row',
    alignItems: 'center',
    padding: S.xl,
    gap: S.md,
  },
  selectIconBg: {
    width: 44,
    height: 44,
    borderRadius: 22,
    backgroundColor: 'rgba(255,255,255,0.2)',
    justifyContent: 'center',
    alignItems: 'center',
  },
  selectIcon: { fontSize: 22 },
  selectTitle: { ...T.h3, color: '#fff' },
  selectDesc: { ...T.bodySm, color: 'rgba(255,255,255,0.75)', marginTop: 2 },
  selectArrow: { ...T.h2, color: 'rgba(255,255,255,0.6)' },
});
