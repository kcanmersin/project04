import { useState, useEffect, useRef, useCallback } from 'react';
import {
  View,
  Text,
  TouchableOpacity,
  StyleSheet,
  ActivityIndicator,
  Animated,
  Alert,
  ScrollView,
  Share,
} from 'react-native';
import { LinearGradient } from 'expo-linear-gradient';
import { useAuth } from '../contexts/AuthContext';
import { petAPI, coupleAPI } from '../services/api';
import { C, S, R, T, Shadow, Glass } from '../theme';

// Goreceli zaman
function timeAgo(dateStr) {
  const diff = Math.floor((Date.now() - new Date(dateStr + 'Z').getTime()) / 1000);
  if (diff < 60) return 'az once';
  if (diff < 3600) return `${Math.floor(diff / 60)}dk once`;
  if (diff < 86400) return `${Math.floor(diff / 3600)} saat once`;
  return `${Math.floor(diff / 86400)} gun once`;
}

const ACTION_META = {
  Feed:  { emoji: '🍖', label: 'besledi',   color: '#22D3A7' },
  Play:  { emoji: '🎾', label: 'oynadi',    color: '#FBBF24' },
  Clean: { emoji: '🧼', label: 'temizledi', color: '#60A5FA' },
};

const StatBar = ({ label, value, color, icon }) => (
  <View style={styles.statItem}>
    <View style={styles.statHeader}>
      <Text style={styles.statIcon}>{icon}</Text>
      <Text style={styles.statLabel}>{label}</Text>
      <Text style={[styles.statValue, value < 30 && { color: C.primary }]}>{value}%</Text>
    </View>
    <View style={styles.statBarBg}>
      <LinearGradient
        colors={value < 30 ? [C.primary, C.primaryLight] : [color, color + '88']}
        start={{ x: 0, y: 0 }}
        end={{ x: 1, y: 0 }}
        style={[styles.statBarFill, { width: `${value}%` }]}
      />
    </View>
  </View>
);

export default function PetHomeScreen({ navigation }) {
  const { logout, user } = useAuth();
  const [pet, setPet] = useState(null);
  const [couple, setCouple] = useState(null);
  const [actions, setActions] = useState([]);
  const [loading, setLoading] = useState(true);
  const [actionLoading, setActionLoading] = useState(null);

  const fadeAnim = useRef(new Animated.Value(0)).current;
  const scaleAnim = useRef(new Animated.Value(0.8)).current;

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const [petRes, coupleRes, actionsRes] = await Promise.all([
        petAPI.getMyPet(),
        coupleAPI.getMyCouple(),
        petAPI.getActions(),
      ]);
      setPet(petRes.data.data);
      setCouple(coupleRes.data.data);
      setActions(actionsRes.data.data || []);
      Animated.parallel([
        Animated.timing(fadeAnim, { toValue: 1, duration: 600, useNativeDriver: true }),
        Animated.spring(scaleAnim, { toValue: 1, friction: 4, useNativeDriver: true }),
      ]).start();
    } catch (error) {
      console.log('Load error:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleAction = useCallback(async (actionFn, actionName) => {
    if (actionLoading) return;
    setActionLoading(actionName);
    try {
      const res = await actionFn();
      setPet(res.data.data);
      // Aksiyon listesini de guncelle
      const actionsRes = await petAPI.getActions();
      setActions(actionsRes.data.data || []);
    } catch (error) {
      Alert.alert('Hata', 'Islem basarisiz oldu.');
    } finally {
      setActionLoading(null);
    }
  }, [actionLoading]);

  const handleChangePet = () => {
    Alert.alert(
      'Hayvanini Degistir',
      `${pet?.name} ile vedalasmak istediginize emin misiniz?`,
      [
        { text: 'Vazgec', style: 'cancel' },
        {
          text: 'Degistir',
          style: 'destructive',
          onPress: async () => {
            try {
              await petAPI.deleteMyPet();
              navigation.replace('PetSelection');
            } catch {
              Alert.alert('Hata', 'Hayvan silinemedi.');
            }
          },
        },
      ]
    );
  };

  const handleCopyCode = () => {
    if (couple?.inviteCode) {
      Share.share({ message: `PetCare davet kodun: ${couple.inviteCode}` });
    }
  };

  const handleDissolveCouple = () => {
    Alert.alert(
      'Cifti Boz',
      'Esinden ayrilmak istediginize emin misiniz? Hayvan sizde kalacak.',
      [
        { text: 'Vazgec', style: 'cancel' },
        {
          text: 'Ayril',
          style: 'destructive',
          onPress: async () => {
            try {
              await coupleAPI.dissolveCouple();
              loadData();
            } catch {
              Alert.alert('Hata', 'Islem basarisiz.');
            }
          },
        },
      ]
    );
  };

  if (loading) {
    return (
      <LinearGradient colors={C.gradBg} style={styles.centered}>
        <ActivityIndicator size="large" color={C.primary} />
      </LinearGradient>
    );
  }

  if (!pet) {
    return (
      <LinearGradient colors={C.gradBg} style={styles.centered}>
        <Text style={styles.errorText}>Hayvan bulunamadi</Text>
      </LinearGradient>
    );
  }

  return (
    <LinearGradient colors={C.gradBg} style={styles.container}>
      <ScrollView contentContainerStyle={styles.scrollContent} showsVerticalScrollIndicator={false}>

        {/* ── HEADER ── */}
        <View style={styles.header}>
          <View style={{ flex: 1 }}>
            <Text style={styles.headerTitle}>{pet.name}</Text>
            <Text style={styles.headerSubtitle}>{pet.templateName} · {pet.categoryName}</Text>
          </View>
          <View style={styles.headerBtns}>
            <TouchableOpacity onPress={handleChangePet} style={styles.btnRed}>
              <Text style={styles.btnRedText}>Degistir</Text>
            </TouchableOpacity>
            <TouchableOpacity onPress={logout} style={styles.btnGhost}>
              <Text style={styles.btnGhostText}>Cikis</Text>
            </TouchableOpacity>
          </View>
        </View>

        {/* ── COUPLE BANNER ── */}
        {couple && (
          <Animated.View style={[styles.coupleBanner, { opacity: fadeAnim }]}>
            {couple.partner ? (
              <View style={styles.coupleRow}>
                <Text style={styles.coupleEmoji}>💕</Text>
                <View style={{ flex: 1 }}>
                  <Text style={styles.coupleNameLine}>
                    {couple.creator.fullName} & {couple.partner.fullName}
                  </Text>
                  <Text style={styles.coupleSubLine}>Birlikte bakiyorsunuz</Text>
                </View>
                <TouchableOpacity onPress={handleDissolveCouple} style={styles.btnSmRed}>
                  <Text style={styles.btnSmRedText}>Ayril</Text>
                </TouchableOpacity>
              </View>
            ) : (
              <TouchableOpacity onPress={handleCopyCode} activeOpacity={0.75}>
                <View style={styles.coupleRow}>
                  <Text style={styles.coupleEmoji}>💌</Text>
                  <View style={{ flex: 1 }}>
                    <Text style={styles.coupleNameLine}>Esini Davet Et</Text>
                    <Text style={styles.coupleSubLine}>Kodunu paylas: <Text style={{ color: C.primary, letterSpacing: 2 }}>{couple.inviteCode}</Text></Text>
                  </View>
                  <View style={styles.btnSmGhost}>
                    <Text style={styles.btnSmGhostText}>Kopyala</Text>
                  </View>
                </View>
              </TouchableOpacity>
            )}
          </Animated.View>
        )}

        {/* ── AVATAR ── */}
        <Animated.View style={[styles.avatarWrap, { opacity: fadeAnim, transform: [{ scale: scaleAnim }] }]}>
          <LinearGradient
            colors={C.gradPrimaryWarm}
            start={{ x: 0, y: 0 }} end={{ x: 1, y: 1 }}
            style={styles.avatarRing}
          >
            <View style={styles.avatarInner}>
              <Text style={styles.avatarEmoji}>{pet.categoryIcon}</Text>
            </View>
          </LinearGradient>
          <Text style={styles.petName}>{pet.name}</Text>
        </Animated.View>

        {/* ── STATS ── */}
        <Animated.View style={[styles.statsBox, { opacity: fadeAnim }]}>
          <StatBar label="Aclik"    value={pet.hunger}      color="#22D3A7" icon="🍖" />
          <StatBar label="Mutluluk" value={pet.happiness}   color="#FBBF24" icon="😊" />
          <StatBar label="Temizlik" value={pet.cleanliness} color="#60A5FA" icon="🧼" />
          <StatBar label="Saglik"   value={pet.health}      color="#E8364E" icon="❤️" />
        </Animated.View>

        {/* ── ACTIONS ── */}
        <Animated.View style={[styles.actionsRow, { opacity: fadeAnim }]}>
          {[
            { key: 'feed',  fn: petAPI.feedPet,    colors: ['#22D3A7','#0D9373'], emoji: '🍖', label: 'Yedir'    },
            { key: 'play',  fn: petAPI.playWithPet, colors: ['#FBBF24','#D97706'], emoji: '🎾', label: 'Oyna'     },
            { key: 'clean', fn: petAPI.cleanPet,   colors: ['#60A5FA','#3B82F6'], emoji: '🧼', label: 'Temizle'  },
          ].map(({ key, fn, colors, emoji, label }) => (
            <TouchableOpacity
              key={key}
              style={styles.actionBtn}
              activeOpacity={0.75}
              onPress={() => handleAction(fn, key)}
              disabled={!!actionLoading}
            >
              <LinearGradient colors={colors} style={styles.actionBtnGrad}>
                {actionLoading === key
                  ? <ActivityIndicator size="small" color="#fff" />
                  : <>
                      <Text style={styles.actionEmoji}>{emoji}</Text>
                      <Text style={styles.actionLabel}>{label}</Text>
                    </>
                }
              </LinearGradient>
            </TouchableOpacity>
          ))}
        </Animated.View>

        {/* ── ACTIVITY LOG ── */}
        {actions.length > 0 && (
          <Animated.View style={[styles.logBox, { opacity: fadeAnim }]}>
            <Text style={styles.logTitle}>Son Aktiviteler</Text>
            {actions.slice(0, 8).map((a) => {
              const meta = ACTION_META[a.actionType] || { emoji: '❓', label: 'yapti', color: C.textSecondary };
              const isMe = a.userId === user?.id;
              return (
                <View key={a.id} style={styles.logRow}>
                  <View style={[styles.logDot, { backgroundColor: meta.color }]} />
                  <View style={{ flex: 1 }}>
                    <Text style={styles.logText}>
                      <Text style={{ color: isMe ? C.text : C.link }}>
                        {isMe ? 'Sen' : a.userName}
                      </Text>
                      {' '}{meta.emoji} {meta.label}
                    </Text>
                  </View>
                  <Text style={styles.logTime}>{timeAgo(a.createdAt)}</Text>
                </View>
              );
            })}
          </Animated.View>
        )}

      </ScrollView>
    </LinearGradient>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  scrollContent: { paddingBottom: 48 },
  centered: { flex: 1, justifyContent: 'center', alignItems: 'center' },
  errorText: { ...T.body, color: C.textSecondary },

  // Header
  header: {
    flexDirection: 'row', alignItems: 'center',
    paddingHorizontal: S.xxl, paddingTop: 60, paddingBottom: S.md,
    gap: S.md,
  },
  headerTitle: { ...T.h2, color: C.text },
  headerSubtitle: { ...T.bodySm, color: C.textSecondary, marginTop: 2 },
  headerBtns: { flexDirection: 'row', gap: S.xs },
  btnRed: {
    paddingHorizontal: S.md, paddingVertical: S.sm,
    borderRadius: R.sm, backgroundColor: 'rgba(232,54,78,0.15)',
    borderWidth: 1, borderColor: C.borderAccent,
  },
  btnRedText: { ...T.label, color: C.primary },
  btnGhost: {
    paddingHorizontal: S.md, paddingVertical: S.sm,
    borderRadius: R.sm, backgroundColor: C.bgSurface,
    borderWidth: 1, borderColor: C.border,
  },
  btnGhostText: { ...T.label, color: C.textSecondary },

  // Couple banner
  coupleBanner: {
    marginHorizontal: S.xxl, marginTop: S.sm,
    ...Glass, borderRadius: R.md, overflow: 'hidden',
  },
  coupleRow: { flexDirection: 'row', alignItems: 'center', padding: S.base, gap: S.md },
  coupleEmoji: { fontSize: 22 },
  coupleNameLine: { ...T.label, color: C.text },
  coupleSubLine: { ...T.bodySm, color: C.textSecondary, marginTop: 2 },
  btnSmRed: {
    paddingHorizontal: S.sm, paddingVertical: 4,
    borderRadius: R.xs, backgroundColor: 'rgba(232,54,78,0.12)',
    borderWidth: 1, borderColor: C.borderAccent,
  },
  btnSmRedText: { ...T.caption, color: C.primary },
  btnSmGhost: {
    paddingHorizontal: S.sm, paddingVertical: 4,
    borderRadius: R.xs, backgroundColor: C.bgSurface,
    borderWidth: 1, borderColor: C.borderLight,
  },
  btnSmGhostText: { ...T.caption, color: C.primary },

  // Avatar
  avatarWrap: { alignItems: 'center', marginTop: S.xl },
  avatarRing: {
    width: 140, height: 140, borderRadius: 70,
    justifyContent: 'center', alignItems: 'center', padding: 4,
    ...Shadow.glow('#E8364E'),
  },
  avatarInner: {
    width: 132, height: 132, borderRadius: 66,
    backgroundColor: C.bgCard, justifyContent: 'center', alignItems: 'center',
  },
  avatarEmoji: { fontSize: 60 },
  petName: { ...T.h1, color: C.text, marginTop: S.lg },

  // Stats
  statsBox: {
    marginTop: S.xxl, marginHorizontal: S.xxl,
    backgroundColor: C.bgCard, borderWidth: 1, borderColor: C.border,
    borderRadius: R.xl, padding: S.xl, gap: S.md,
  },
  statItem: { gap: S.xs },
  statHeader: { flexDirection: 'row', alignItems: 'center', gap: S.xs },
  statIcon: { fontSize: 14 },
  statLabel: { ...T.label, color: C.textSecondary, flex: 1 },
  statValue: { ...T.label, color: C.text },
  statBarBg: { height: 8, borderRadius: 4, backgroundColor: C.bgSurface, overflow: 'hidden' },
  statBarFill: { height: '100%', borderRadius: 4 },

  // Action buttons
  actionsRow: {
    flexDirection: 'row', gap: S.md,
    marginTop: S.xl, marginHorizontal: S.xxl,
  },
  actionBtn: { flex: 1, borderRadius: R.lg, overflow: 'hidden', ...Shadow.sm },
  actionBtnGrad: {
    paddingVertical: S.lg, alignItems: 'center', gap: S.xs,
    minHeight: 80, justifyContent: 'center',
  },
  actionEmoji: { fontSize: 26 },
  actionLabel: { ...T.buttonSm, color: '#fff' },

  // Activity log
  logBox: {
    marginTop: S.xl, marginHorizontal: S.xxl,
    backgroundColor: C.bgCard, borderWidth: 1, borderColor: C.border,
    borderRadius: R.xl, padding: S.xl,
  },
  logTitle: { ...T.label, color: C.textSecondary, marginBottom: S.md },
  logRow: {
    flexDirection: 'row', alignItems: 'center',
    gap: S.sm, paddingVertical: S.xs,
  },
  logDot: { width: 8, height: 8, borderRadius: 4 },
  logText: { ...T.bodySm, color: C.text, flex: 1 },
  logTime: { ...T.caption, color: C.textTertiary },
});
