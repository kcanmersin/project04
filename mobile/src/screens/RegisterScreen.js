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
  ScrollView,
  Animated,
} from 'react-native';
import { LinearGradient } from 'expo-linear-gradient';
import { useAuth } from '../contexts/AuthContext';
import { C, S, R, T, Shadow } from '../theme';

export default function RegisterScreen({ navigation }) {
  const { register } = useAuth();
  const [fullName, setFullName] = useState('kcanmersin');
  const [email, setEmail] = useState('kcdev@gmail.com');
  const [password, setPassword] = useState('Test1234!');
  const [confirmPassword, setConfirmPassword] = useState('Test1234!');
  const [loading, setLoading] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [focusedField, setFocusedField] = useState(null);

  const fadeAnim = useRef(new Animated.Value(0)).current;
  const slideAnim = useRef(new Animated.Value(30)).current;

  useEffect(() => {
    Animated.parallel([
      Animated.timing(fadeAnim, { toValue: 1, duration: 700, useNativeDriver: true }),
      Animated.timing(slideAnim, { toValue: 0, duration: 700, useNativeDriver: true }),
    ]).start();
  }, []);

  const handleRegister = async () => {
    if (!fullName.trim() || !email.trim() || !password.trim() || !confirmPassword.trim()) {
      Alert.alert('Hata', 'Lutfen tum alanlari doldurun.');
      return;
    }
    if (password !== confirmPassword) {
      Alert.alert('Hata', 'Sifreler eslesimiyor.');
      return;
    }
    if (password.length < 6) {
      Alert.alert('Hata', 'Sifre en az 6 karakter olmali.');
      return;
    }

    setLoading(true);
    try {
      await register(email.trim(), fullName.trim(), password, confirmPassword);
    } catch (error) {
      const msg =
        error.response?.data?.error ||
        error.response?.data?.message ||
        'Kayit basarisiz. Tekrar deneyin.';
      Alert.alert('Kayit Hatasi', msg);
    } finally {
      setLoading(false);
    }
  };

  const renderInput = (label, value, setter, fieldKey, options = {}) => (
    <View style={styles.inputContainer}>
      <Text style={styles.inputLabel}>{label}</Text>
      <View
        style={[
          styles.inputWrapper,
          focusedField === fieldKey && styles.inputWrapperFocused,
        ]}
      >
        <TextInput
          style={[styles.input, options.hasEye && { flex: 1 }]}
          placeholder={options.placeholder || ''}
          placeholderTextColor={C.textMuted}
          value={value}
          onChangeText={setter}
          secureTextEntry={options.secure && !showPassword}
          keyboardType={options.keyboardType || 'default'}
          autoCapitalize={options.autoCapitalize || 'none'}
          autoCorrect={options.autoCorrect ?? false}
          onFocus={() => setFocusedField(fieldKey)}
          onBlur={() => setFocusedField(null)}
        />
        {options.hasEye && (
          <TouchableOpacity
            style={styles.eyeBtn}
            onPress={() => setShowPassword(!showPassword)}
            hitSlop={{ top: 10, bottom: 10, left: 10, right: 10 }}
          >
            <Text style={styles.eyeText}>
              {showPassword ? '🙈' : '👁️'}
            </Text>
          </TouchableOpacity>
        )}
      </View>
    </View>
  );

  return (
    <LinearGradient colors={C.gradBg} style={styles.container}>
      <View style={styles.orbContainer}>
        <View style={[styles.orb, styles.orbTop]} />
        <View style={[styles.orb, styles.orbBottom]} />
      </View>

      <KeyboardAvoidingView
        style={styles.keyboardView}
        behavior={Platform.OS === 'ios' ? 'padding' : 'height'}
      >
        <ScrollView
          contentContainerStyle={styles.scrollContent}
          keyboardShouldPersistTaps="handled"
          showsVerticalScrollIndicator={false}
        >
          <Animated.View
            style={[
              styles.inner,
              { opacity: fadeAnim, transform: [{ translateY: slideAnim }] },
            ]}
          >
            <View style={styles.header}>
              <View style={styles.logoMark}>
                <LinearGradient
                  colors={[C.ember, C.primary]}
                  start={{ x: 0, y: 0 }}
                  end={{ x: 1, y: 1 }}
                  style={styles.logoGradient}
                >
                  <Text style={styles.logoIconText}>+</Text>
                </LinearGradient>
              </View>
              <Text style={styles.title}>Hesap Olustur</Text>
              <Text style={styles.subtitle}>Project04'e katil</Text>
            </View>

            <View style={styles.form}>
              {renderInput('Ad Soyad', fullName, setFullName, 'name', {
                placeholder: 'John Doe',
                autoCapitalize: 'words',
              })}
              {renderInput('E-posta', email, setEmail, 'email', {
                placeholder: 'ornek@email.com',
                keyboardType: 'email-address',
              })}
              {renderInput('Sifre', password, setPassword, 'password', {
                placeholder: 'En az 6 karakter',
                secure: true,
                hasEye: true,
              })}
              {renderInput('Sifre Tekrar', confirmPassword, setConfirmPassword, 'confirm', {
                placeholder: 'Sifreyi tekrar girin',
                secure: true,
              })}

              <TouchableOpacity
                style={[styles.registerBtn, loading && styles.btnDisabled]}
                onPress={handleRegister}
                disabled={loading}
                activeOpacity={0.85}
              >
                <LinearGradient
                  colors={loading ? [C.primaryDark, C.primaryDark] : C.gradPrimaryWarm}
                  start={{ x: 0, y: 0 }}
                  end={{ x: 1, y: 0 }}
                  style={styles.registerBtnGradient}
                >
                  {loading ? (
                    <ActivityIndicator color="#fff" />
                  ) : (
                    <Text style={styles.registerBtnText}>Kayit Ol</Text>
                  )}
                </LinearGradient>
              </TouchableOpacity>
            </View>

            <View style={styles.footer}>
              <Text style={styles.footerText}>Zaten hesabin var mi? </Text>
              <TouchableOpacity onPress={() => navigation.goBack()}>
                <Text style={styles.footerLink}>Giris Yap</Text>
              </TouchableOpacity>
            </View>
          </Animated.View>
        </ScrollView>
      </KeyboardAvoidingView>
    </LinearGradient>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  keyboardView: { flex: 1 },
  scrollContent: { flexGrow: 1, justifyContent: 'center' },
  orbContainer: { position: 'absolute', width: '100%', height: '100%' },
  orb: { position: 'absolute', borderRadius: 999 },
  orbTop: {
    width: 300, height: 300, backgroundColor: C.ember,
    opacity: 0.05, top: -80, left: -100,
  },
  orbBottom: {
    width: 280, height: 280, backgroundColor: C.primary,
    opacity: 0.06, bottom: 20, right: -100,
  },
  inner: { paddingHorizontal: S.xxl, paddingVertical: S.xxxl },
  header: { alignItems: 'center', marginBottom: S.xxl + S.sm },
  logoMark: { marginBottom: S.lg, ...Shadow.glow(C.ember) },
  logoGradient: { width: 56, height: 56, borderRadius: R.md, justifyContent: 'center', alignItems: 'center' },
  logoIconText: { fontSize: 28, fontWeight: '300', color: '#fff' },
  title: { ...T.h1, color: C.text },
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
  registerBtn: { borderRadius: R.md, overflow: 'hidden', marginTop: S.sm, ...Shadow.glow(C.primary) },
  btnDisabled: { opacity: 0.6 },
  registerBtnGradient: { paddingVertical: S.base + 2, alignItems: 'center', justifyContent: 'center' },
  registerBtnText: { ...T.button, color: '#fff' },
  footer: { flexDirection: 'row', justifyContent: 'center', marginTop: S.xxl + S.sm },
  footerText: { ...T.bodySm, color: C.textSecondary },
  footerLink: { ...T.bodySm, color: C.primary, fontWeight: '700' },
});
