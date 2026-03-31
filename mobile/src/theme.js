import { Dimensions } from 'react-native';

const { width, height } = Dimensions.get('window');

export const SCREEN = { width, height };

// Color Palette
export const C = {
  bg: '#060610',
  bgAlt: '#0B0B1A',
  bgCard: '#0F1022',
  bgSurface: 'rgba(255,255,255,0.035)',
  bgSurfaceHover: 'rgba(255,255,255,0.06)',
  bgInput: 'rgba(255,255,255,0.05)',
  bgInputFocus: 'rgba(255,255,255,0.08)',

  primary: '#E8364E',
  primaryLight: '#FF6B6B',
  primaryDark: '#C41E3A',
  ember: '#FF8C42',

  save: '#22D3A7',
  saveDark: '#0D9373',
  skip: '#FF4757',
  link: '#60A5FA',
  warning: '#FBBF24',

  text: '#F5F5F7',
  textSecondary: 'rgba(245,245,247,0.55)',
  textTertiary: 'rgba(245,245,247,0.30)',
  textMuted: 'rgba(245,245,247,0.18)',

  border: 'rgba(255,255,255,0.06)',
  borderLight: 'rgba(255,255,255,0.10)',
  borderAccent: 'rgba(232,54,78,0.35)',

  gradBg: ['#060610', '#0B0B1A', '#0F0A1A'],
  gradCard: ['#0F1022', '#141428'],
  gradPrimary: ['#E8364E', '#FF6B6B'],
  gradPrimaryWarm: ['#E8364E', '#FF8C42'],
  gradSurface: ['rgba(255,255,255,0.05)', 'rgba(255,255,255,0.02)'],
  gradGlass: ['rgba(255,255,255,0.08)', 'rgba(255,255,255,0.02)'],
  gradOverlay: ['transparent', 'rgba(6,6,16,0.6)', 'rgba(6,6,16,0.95)'],
  gradTab: ['rgba(15,16,34,0.0)', 'rgba(15,16,34,0.85)', '#0F1022'],
};

// Spacing Scale
export const S = {
  xs: 4,
  sm: 8,
  md: 12,
  base: 16,
  lg: 20,
  xl: 24,
  xxl: 32,
  xxxl: 40,
  huge: 56,
};

// Border Radius
export const R = {
  xs: 6,
  sm: 10,
  md: 14,
  lg: 18,
  xl: 24,
  full: 999,
};

// Typography
export const T = {
  hero: { fontSize: 36, fontWeight: '800', letterSpacing: -0.5 },
  h1: { fontSize: 28, fontWeight: '800', letterSpacing: -0.3 },
  h2: { fontSize: 22, fontWeight: '700', letterSpacing: 0 },
  h3: { fontSize: 18, fontWeight: '700', letterSpacing: 0 },
  body: { fontSize: 15, fontWeight: '400', lineHeight: 22 },
  bodySm: { fontSize: 13, fontWeight: '400', lineHeight: 18 },
  caption: { fontSize: 11, fontWeight: '600', letterSpacing: 0.5 },
  label: { fontSize: 13, fontWeight: '600' },
  button: { fontSize: 16, fontWeight: '700', letterSpacing: 0.5 },
  buttonSm: { fontSize: 14, fontWeight: '700' },
  tag: { fontSize: 10, fontWeight: '700', letterSpacing: 1, textTransform: 'uppercase' },
};

// Shadows
export const Shadow = {
  sm: {
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.25,
    shadowRadius: 4,
    elevation: 3,
  },
  md: {
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 4 },
    shadowOpacity: 0.35,
    shadowRadius: 8,
    elevation: 6,
  },
  lg: {
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 8 },
    shadowOpacity: 0.45,
    shadowRadius: 16,
    elevation: 10,
  },
  glow: (color = '#E8364E') => ({
    shadowColor: color,
    shadowOffset: { width: 0, height: 4 },
    shadowOpacity: 0.5,
    shadowRadius: 16,
    elevation: 8,
  }),
};

// Common Glass Surface
export const Glass = {
  backgroundColor: 'rgba(255,255,255,0.04)',
  borderWidth: 1,
  borderColor: C.border,
  borderRadius: R.md,
};

export const GlassLight = {
  backgroundColor: 'rgba(255,255,255,0.06)',
  borderWidth: 1,
  borderColor: C.borderLight,
  borderRadius: R.md,
};
