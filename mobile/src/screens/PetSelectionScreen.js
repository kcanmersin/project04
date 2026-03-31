import React, { useState, useEffect, useRef } from 'react';
import {
  View,
  Text,
  TouchableOpacity,
  StyleSheet,
  FlatList,
  ScrollView,
  ActivityIndicator,
  Alert,
  Modal,
  TextInput,
  Animated,
  Dimensions,
} from 'react-native';
import { LinearGradient } from 'expo-linear-gradient';
import { C, S, R, T, Shadow } from '../theme';
import { petAPI } from '../services/api';

const { width } = Dimensions.get('window');
const CARD_WIDTH = (width - S.xxl * 2 - S.md) / 2;

export default function PetSelectionScreen({ navigation }) {
  const [categories, setCategories] = useState([]);
  const [activeCategory, setActiveCategory] = useState(null);
  const [loading, setLoading] = useState(true);
  const [selectedTemplate, setSelectedTemplate] = useState(null);
  const [petName, setPetName] = useState('');
  const [creating, setCreating] = useState(false);
  const [modalVisible, setModalVisible] = useState(false);

  const fadeAnim = useRef(new Animated.Value(0)).current;
  const slideAnim = useRef(new Animated.Value(30)).current;

  useEffect(() => {
    loadCategories();
    Animated.parallel([
      Animated.timing(fadeAnim, { toValue: 1, duration: 700, useNativeDriver: true }),
      Animated.timing(slideAnim, { toValue: 0, duration: 700, useNativeDriver: true }),
    ]).start();
  }, []);

  const loadCategories = async () => {
    try {
      const res = await petAPI.getCategories();
      const data = res.data.data;
      setCategories(data);
      if (data.length > 0) setActiveCategory(data[0].id);
    } catch (error) {
      Alert.alert('Hata', 'Kategoriler yuklenemedi.');
    } finally {
      setLoading(false);
    }
  };

  const handleSelectTemplate = (template) => {
    setSelectedTemplate(template);
    setPetName('');
    setModalVisible(true);
  };

  const handleCreatePet = async () => {
    if (!petName.trim()) {
      Alert.alert('Hata', 'Hayvanina bir isim ver!');
      return;
    }
    setCreating(true);
    try {
      await petAPI.createPet(selectedTemplate.id, petName.trim());
      setModalVisible(false);
      navigation.replace('PetHome');
    } catch (error) {
      const msg = error.response?.data?.error || 'Hayvan olusturulamadi.';
      Alert.alert('Hata', msg);
    } finally {
      setCreating(false);
    }
  };

  const activeTemplates = categories.find(c => c.id === activeCategory)?.templates || [];

  const renderCategoryTab = (cat) => {
    const isActive = cat.id === activeCategory;
    return (
      <TouchableOpacity
        key={cat.id}
        style={[styles.tab, isActive && styles.tabActive]}
        onPress={() => setActiveCategory(cat.id)}
        activeOpacity={0.7}
      >
        <Text style={styles.tabIcon}>{cat.icon}</Text>
        <Text style={[styles.tabText, isActive && styles.tabTextActive]}>{cat.name}</Text>
      </TouchableOpacity>
    );
  };

  const renderTemplateCard = ({ item }) => (
    <TouchableOpacity
      style={styles.card}
      onPress={() => handleSelectTemplate(item)}
      activeOpacity={0.8}
    >
      <LinearGradient colors={C.gradCard} style={styles.cardGradient}>
        <View style={styles.cardImagePlaceholder}>
          <Text style={styles.cardEmoji}>
            {categories.find(c => c.id === activeCategory)?.icon || '🐾'}
          </Text>
        </View>
        <Text style={styles.cardName}>{item.name}</Text>
        <Text style={styles.cardDesc} numberOfLines={2}>{item.description}</Text>
      </LinearGradient>
    </TouchableOpacity>
  );

  if (loading) {
    return (
      <LinearGradient colors={C.gradBg} style={styles.loadingContainer}>
        <ActivityIndicator size="large" color={C.primary} />
      </LinearGradient>
    );
  }

  return (
    <LinearGradient colors={C.gradBg} style={styles.container}>
      <Animated.View style={[styles.content, { opacity: fadeAnim, transform: [{ translateY: slideAnim }] }]}>
        <View style={styles.header}>
          <Text style={styles.title}>Hayvanini Sec</Text>
          <Text style={styles.subtitle}>Birlikte bakacaginiz dostunuzu secin</Text>
        </View>

        <ScrollView
          horizontal
          showsHorizontalScrollIndicator={false}
          contentContainerStyle={styles.tabsContainer}
          style={styles.tabsScroll}
        >
          {categories.map(renderCategoryTab)}
        </ScrollView>

        <FlatList
          data={activeTemplates}
          renderItem={renderTemplateCard}
          keyExtractor={(item) => item.id}
          numColumns={2}
          columnWrapperStyle={styles.row}
          contentContainerStyle={styles.grid}
          showsVerticalScrollIndicator={false}
        />
      </Animated.View>

      <Modal visible={modalVisible} transparent animationType="fade">
        <View style={styles.modalOverlay}>
          <View style={styles.modalContent}>
            <LinearGradient colors={C.gradCard} style={styles.modalGradient}>
              <Text style={styles.modalEmoji}>
                {categories.find(c => c.id === activeCategory)?.icon || '🐾'}
              </Text>
              <Text style={styles.modalTitle}>{selectedTemplate?.name}</Text>
              <Text style={styles.modalSubtitle}>Hayvanina bir isim ver</Text>

              <View style={styles.modalInputWrapper}>
                <TextInput
                  style={styles.modalInput}
                  placeholder="Ornek: Pamuk"
                  placeholderTextColor={C.textMuted}
                  value={petName}
                  onChangeText={setPetName}
                  autoFocus
                  maxLength={50}
                />
              </View>

              <View style={styles.modalButtons}>
                <TouchableOpacity
                  style={styles.modalCancelBtn}
                  onPress={() => setModalVisible(false)}
                >
                  <Text style={styles.modalCancelText}>Vazgec</Text>
                </TouchableOpacity>

                <TouchableOpacity
                  style={[styles.modalConfirmBtn, creating && { opacity: 0.6 }]}
                  onPress={handleCreatePet}
                  disabled={creating}
                  activeOpacity={0.85}
                >
                  <LinearGradient
                    colors={C.gradPrimaryWarm}
                    start={{ x: 0, y: 0 }}
                    end={{ x: 1, y: 0 }}
                    style={styles.modalConfirmGradient}
                  >
                    {creating ? (
                      <ActivityIndicator color="#fff" size="small" />
                    ) : (
                      <Text style={styles.modalConfirmText}>Sahiplen</Text>
                    )}
                  </LinearGradient>
                </TouchableOpacity>
              </View>
            </LinearGradient>
          </View>
        </View>
      </Modal>
    </LinearGradient>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  loadingContainer: { flex: 1, justifyContent: 'center', alignItems: 'center' },
  content: { flex: 1, paddingTop: 60 },
  header: { paddingHorizontal: S.xxl, marginBottom: S.xl },
  title: { ...T.h1, color: C.text },
  subtitle: { ...T.bodySm, color: C.textSecondary, marginTop: S.xs },
  tabsScroll: { maxHeight: 52, marginBottom: S.lg },
  tabsContainer: { paddingHorizontal: S.xxl, gap: S.sm },
  tab: {
    flexDirection: 'row', alignItems: 'center',
    paddingHorizontal: S.base, paddingVertical: S.sm + 2,
    borderRadius: R.full, backgroundColor: C.bgSurface,
    borderWidth: 1, borderColor: C.border, gap: S.xs + 2,
  },
  tabActive: { backgroundColor: 'rgba(232,54,78,0.15)', borderColor: C.borderAccent },
  tabIcon: { fontSize: 18 },
  tabText: { ...T.label, color: C.textSecondary },
  tabTextActive: { color: C.primary },
  grid: { paddingHorizontal: S.xxl, paddingBottom: S.xxl },
  row: { justifyContent: 'space-between', marginBottom: S.md },
  card: { width: CARD_WIDTH, borderRadius: R.lg, overflow: 'hidden', ...Shadow.md },
  cardGradient: {
    padding: S.base, alignItems: 'center',
    borderWidth: 1, borderColor: C.border, borderRadius: R.lg,
  },
  cardImagePlaceholder: {
    width: 72, height: 72, borderRadius: R.xl,
    backgroundColor: C.bgSurface, justifyContent: 'center',
    alignItems: 'center', marginBottom: S.md,
  },
  cardEmoji: { fontSize: 36 },
  cardName: { ...T.h3, color: C.text, textAlign: 'center' },
  cardDesc: { ...T.bodySm, color: C.textSecondary, textAlign: 'center', marginTop: S.xs },
  modalOverlay: {
    flex: 1, backgroundColor: 'rgba(0,0,0,0.7)',
    justifyContent: 'center', alignItems: 'center', paddingHorizontal: S.xxl,
  },
  modalContent: { width: '100%', borderRadius: R.xl, overflow: 'hidden' },
  modalGradient: {
    padding: S.xl, alignItems: 'center',
    borderWidth: 1, borderColor: C.border, borderRadius: R.xl,
  },
  modalEmoji: { fontSize: 56, marginBottom: S.md },
  modalTitle: { ...T.h2, color: C.text },
  modalSubtitle: { ...T.bodySm, color: C.textSecondary, marginTop: S.xs, marginBottom: S.xl },
  modalInputWrapper: {
    width: '100%', backgroundColor: C.bgInput,
    borderRadius: R.md, borderWidth: 1, borderColor: C.border, marginBottom: S.xl,
  },
  modalInput: {
    paddingHorizontal: S.lg, paddingVertical: S.base,
    fontSize: 16, color: C.text, textAlign: 'center',
  },
  modalButtons: { flexDirection: 'row', gap: S.md, width: '100%' },
  modalCancelBtn: {
    flex: 1, paddingVertical: S.base, alignItems: 'center',
    borderRadius: R.md, backgroundColor: C.bgSurface,
    borderWidth: 1, borderColor: C.border,
  },
  modalCancelText: { ...T.button, color: C.textSecondary },
  modalConfirmBtn: { flex: 1, borderRadius: R.md, overflow: 'hidden' },
  modalConfirmGradient: { paddingVertical: S.base, alignItems: 'center' },
  modalConfirmText: { ...T.button, color: '#fff' },
});
