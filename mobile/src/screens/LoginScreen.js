import React, { useState, useRef, useEffect } from 'react';
import {
  View,
  Text,
  TextInput,
  TouchableOpacity,
  StyleSheet,
  KeyboardAvoidingView,
  Platform,
  Alert,
  ActivityIndicator,
  Animated,
} from 'react-native';
import { LinearGradient } from 'expo-linear-gradient';
import { useAuth } from '../contexts/AuthContext';
import { C, S, R, T, Shadow } from '../theme';

export default function LoginScreen({ navigation }) {
  const { login } = useAuth();
  const [email, setEmail] = useState('kcdev@gmail.com');
  const [password, setPassword] = useState('Test1234!');
  const [loading, setLoading] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [emailFocused, setEmailFocused] = useState(false);
  const [passwordFocused, setPasswordFocused] = useState(false);

  const fadeAnim = useRef(new Animated.Value(0)).current;
  const slideAnim = useRef(new Animated.Value(30)).current;
  const formFade = useRef(new Animated.Value(0)).current;
  const formSlide = useRef(new Animated.Value(40)).current;

  useEffect(() => {
    Animated.stagger(200, [
      Animated.parallel([
        Animated.timing(fadeAnim, { toValue: 1, duration: 700, useNativeDriver: true }),
        Animated.timing(slideAnim, { toValue: 0, duration: 700, useNativeDriver: true }),
      ]),
      Animated.parallel([
        Animated.timing(formFade, { toValue: 1, duration: 600, useNativeDriver: true }),
        Animated.timing(formSlide, { toValue: 0, duration: 600, useNativeDriver: true }),
      ]),
    ]).start();
  }, []);

  const handleLogin = async () => {
    if (!email.trim() || !password.trim()) {
      Alert.alert('Hata', 'Lutfen tum alanlari doldurun.');
      return;
    }

    setLoading(true);
    try {
      await login(email.trim(), password);
    } catch (error) {
      const msg =
        error.response?.data?.error ||
        error.response?.data?.message ||
        'Giris basarisiz. Tekrar deneyin.';
      Alert.alert('Giris Hatasi', msg);
    } finally {
      setLoading(false);
    }
  };

  return (
    <LinearGradient colors={C.gradBg} style={styles.container}>
      <View style={styles.orbContainer}>
        <View style={styles.orbTop} />
        <View style={styles.orbBottom} />
      </View>

      <KeyboardAvoidingView
        style={styles.keyboardView}
        behavior={Platform.OS === 'ios' ? 'padding' : 'height'}
      >
        <View style={styles.inner}>
          <Animated.View
            style={[
              styles.header,
              { opacity: fadeAnim, transform: [{ translateY: slideAnim }] },
            ]}
          >
            <View style={styles.logoMark}>
              <LinearGradient
                colors={C.gradPrimaryWarm}
                start={{ x: 0, y: 0 }}
                end={{ x: 1, y: 1 }}
                style={styles.logoGradient}
              >
                <Text style={styles.logoText}>P</Text>
              </LinearGradient>
            </View>
            <Text style={styles.appName}>Project04</Text>
            <Text style={styles.subtitle}>Hosgeldiniz</Text>
          </Animated.View>

          <Animated.View
            style={[
              styles.form,
              { opacity: formFade, transform: [{ translateY: formSlide }] },
            ]}
          >
            <View style={styles.inputContainer}>
              <Text style={styles.inputLabel}>E-posta</Text>
              <View
                style={[
                  styles.inputWrapper,
                  emailFocused && styles.inputWrapperFocused,
                ]}
              >
                <TextInput
                  style={styles.input}
                  placeholder="ornek@email.com"
                  placeholderTextColor={C.textMuted}
                  value={email}
                  onChangeText={setEmail}
                  keyboardType="email-address"
                  autoCapitalize="none"
                  autoCorrect={false}
                  onFocus={() => setEmailFocused(true)}
                  onBlur={() => setEmailFocused(false)}
                />
              </View>
            </View>

            <View style={styles.inputContainer}>
              <Text style={styles.inputLabel}>Sifre</Text>
              <View
                style={[
                  styles.inputWrapper,
                  passwordFocused && styles.inputWrapperFocused,
                ]}
              >
                <TextInput
                  style={[styles.input, { flex: 1 }]}
                  placeholder="********"
                  placeholderTextColor={C.textMuted}
                  value={password}
                  onChangeText={setPassword}
                  secureTextEntry={!showPassword}
                  onFocus={() => setPasswordFocused(true)}
                  onBlur={() => setPasswordFocused(false)}
                />
                <TouchableOpacity
                  style={styles.eyeBtn}
                  onPress={() => setShowPassword(!showPassword)}
                  hitSlop={{ top: 10, bottom: 10, left: 10, right: 10 }}
                >
                  <Text style={styles.eyeText}>
                    {showPassword ? '🙈' : '👁️'}
                  </Text>
                </TouchableOpacity>
              </View>
            </View>

            <TouchableOpacity
              style={[styles.loginBtn, loading && styles.loginBtnDisabled]}
              onPress={handleLogin}
              disabled={loading}
              activeOpacity={0.85}
            >
              <LinearGradient
                colors={loading ? [C.primaryDark, C.primaryDark] : C.gradPrimaryWarm}
                start={{ x: 0, y: 0 }}
                end={{ x: 1, y: 0 }}
                style={styles.loginBtnGradient}
              >
                {loading ? (
                  <ActivityIndicator color="#fff" />
                ) : (
                  <Text style={styles.loginBtnText}>Giris Yap</Text>
                )}
              </LinearGradient>
            </TouchableOpacity>
          </Animated.View>

          <Animated.View style={[styles.footer, { opacity: formFade }]}>
            <Text style={styles.footerText}>Hesabin yok mu? </Text>
            <TouchableOpacity onPress={() => navigation.navigate('Register')}>
              <Text style={styles.footerLink}>Kayit Ol</Text>
            </TouchableOpacity>
          </Animated.View>
        </View>
      </KeyboardAvoidingView>
    </LinearGradient>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  keyboardView: { flex: 1 },
  orbContainer: { position: 'absolute', width: '100%', height: '100%' },
  orbTop: {
    position: 'absolute', width: 350, height: 350, borderRadius: 175,
    backgroundColor: C.primary, opacity: 0.06, top: -100, right: -120,
  },
  orbBottom: {
    position: 'absolute', width: 250, height: 250, borderRadius: 125,
    backgroundColor: C.ember, opacity: 0.05, bottom: 50, left: -80,
  },
  inner: { flex: 1, justifyContent: 'center', paddingHorizontal: S.xxl },
  header: { alignItems: 'center', marginBottom: S.xxxl + S.sm },
  logoMark: { marginBottom: S.lg, ...Shadow.glow(C.primary) },
  logoGradient: { width: 64, height: 64, borderRadius: R.lg, justifyContent: 'center', alignItems: 'center' },
  logoText: { fontSize: 32, fontWeight: '900', color: '#fff' },
  appName: { ...T.hero, color: C.text, letterSpacing: 2 },
  subtitle: { ...T.bodySm, color: C.textSecondary, marginTop: S.xs },
  form: { gap: S.base },
  inputContainer: { gap: S.xs + 2 },
  inputLabel: { ...T.label, color: C.textSecondary, marginLeft: S.xs },
  inputWrapper: {
    backgroundColor: C.bgInput, borderRadius: R.md, borderWidth: 1,
    borderColor: C.border, flexDirection: 'row', alignItems: 'center',
  },
  inputWrapperFocused: { borderColor: C.borderAccent, backgroundColor: C.bgInputFocus },
  input: { paddingHorizontal: S.lg, paddingVertical: S.base, fontSize: 15, color: C.text },
  eyeBtn: { position: 'absolute', right: S.base, padding: S.xs },
  eyeText: { fontSize: 18 },
  loginBtn: {
    borderRadius: R.md, overflow: 'hidden', marginTop: S.sm, ...Shadow.glow(C.primary),
  },
  loginBtnDisabled: { opacity: 0.6 },
  loginBtnGradient: { paddingVertical: S.base + 2, alignItems: 'center', justifyContent: 'center' },
  loginBtnText: { ...T.button, color: '#fff' },
  footer: { flexDirection: 'row', justifyContent: 'center', marginTop: S.xxl + S.sm },
  footerText: { ...T.bodySm, color: C.textSecondary },
  footerLink: { ...T.bodySm, color: C.primary, fontWeight: '700' },
});
