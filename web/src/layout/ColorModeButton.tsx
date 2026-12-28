import DarkModeOutlined from '@mui/icons-material/DarkModeOutlined'
import LightModeOutlined from '@mui/icons-material/LightModeOutlined'
import IconButton from '@mui/material/IconButton'
import { useColorScheme } from '@mui/material/styles'
import Tooltip from '@mui/material/Tooltip'
import { useTranslation } from 'react-i18next'

export function ColorModeButton() {
  const { t } = useTranslation()
  const { mode, systemMode, setMode } = useColorScheme()

  // Until the user chooses a mode, the app follows the setting on their phone or computer.
  const currentMode = mode === 'system' ? systemMode : mode
  const isDark = currentMode === 'dark'
  const label = isDark ? t('topBar.switchToLightMode') : t('topBar.switchToDarkMode')

  return (
    <Tooltip title={label}>
      <IconButton color="inherit" aria-label={label} onClick={() => setMode(isDark ? 'light' : 'dark')}>
        {isDark ? <LightModeOutlined /> : <DarkModeOutlined />}
      </IconButton>
    </Tooltip>
  )
}
