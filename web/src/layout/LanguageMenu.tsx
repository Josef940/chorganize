import Translate from '@mui/icons-material/Translate'
import IconButton from '@mui/material/IconButton'
import Menu from '@mui/material/Menu'
import MenuItem from '@mui/material/MenuItem'
import Tooltip from '@mui/material/Tooltip'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'
import { languages } from '../translations/i18n.ts'

export function LanguageMenu() {
  const { t, i18n } = useTranslation()
  const [menuButton, setMenuButton] = useState<HTMLElement | null>(null)
  const isOpen = menuButton !== null

  function chooseLanguage(languageCode: string) {
    void i18n.changeLanguage(languageCode)
    setMenuButton(null)
  }

  return (
    <>
      <Tooltip title={t('topBar.chooseLanguage')}>
        <IconButton
          color="inherit"
          aria-label={t('topBar.chooseLanguage')}
          aria-haspopup="menu"
          aria-expanded={isOpen}
          onClick={(event) => setMenuButton(event.currentTarget)}
        >
          <Translate />
        </IconButton>
      </Tooltip>
      <Menu anchorEl={menuButton} open={isOpen} onClose={() => setMenuButton(null)}>
        {languages.map((language) => (
          <MenuItem
            key={language.code}
            lang={language.code}
            selected={language.code === i18n.resolvedLanguage}
            onClick={() => chooseLanguage(language.code)}
          >
            {language.name}
          </MenuItem>
        ))}
      </Menu>
    </>
  )
}
