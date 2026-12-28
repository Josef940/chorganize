import { createTheme } from '@mui/material/styles'

export const theme = createTheme({
  // Adds the chosen color mode to the html element, so the user can switch it.
  cssVariables: { colorSchemeSelector: 'data-color-scheme' },
  colorSchemes: {
    light: {
      palette: {
        primary: { main: '#0F766E', contrastText: '#FFFFFF' },
        secondary: { main: '#F59E0B', contrastText: '#1C1917' },
        background: { default: '#FAFAF9', paper: '#FFFFFF' },
        text: { primary: '#1C1917', secondary: '#57534E' },
        divider: '#E7E5E4',
      },
    },
    dark: {
      palette: {
        primary: { main: '#2DD4BF', contrastText: '#042F2E' },
        secondary: { main: '#FBBF24', contrastText: '#1C1917' },
        background: { default: '#0F0E0D', paper: '#1C1917' },
        text: { primary: '#FAFAF9', secondary: '#A8A29E' },
        divider: '#33302D',
      },
    },
  },
  shape: { borderRadius: 12 },
  typography: {
    fontFamily: '"Inter Variable", system-ui, sans-serif',
    h1: {
      fontSize: 'clamp(2.5rem, 6vw, 4rem)',
      fontWeight: 750,
      letterSpacing: '-0.035em',
      lineHeight: 1.05,
      textWrap: 'balance',
    },
    h2: { fontSize: '2rem', fontWeight: 700, letterSpacing: '-0.025em' },
    h3: { fontSize: '1.375rem', fontWeight: 650, letterSpacing: '-0.015em' },
    button: { textTransform: 'none', fontWeight: 600 },
  },
  components: {
    MuiButton: {
      defaultProps: { disableElevation: true },
      styleOverrides: { root: { minHeight: 44, paddingInline: 20 } },
    },
    MuiDialog: {
      styleOverrides: {
        // In dark mode, MUI makes dialogs gray with a background image. Without it, they look like the cards.
        paper: ({ theme }) => ({
          borderRadius: 20,
          border: `1px solid ${theme.vars?.palette.divider}`,
          backgroundImage: 'none',
        }),
      },
    },
    MuiCard: {
      defaultProps: { variant: 'outlined' },
      styleOverrides: {
        root: { borderRadius: 20, boxShadow: '0 1px 2px rgb(28 25 23 / 0.04), 0 8px 24px rgb(28 25 23 / 0.05)' },
      },
    },
  },
})
