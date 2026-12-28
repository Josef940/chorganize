import AppBar from '@mui/material/AppBar'
import Container from '@mui/material/Container'
import Stack from '@mui/material/Stack'
import Toolbar from '@mui/material/Toolbar'
import type { User } from '../session/useUser.ts'
import { ColorModeButton } from './ColorModeButton.tsx'
import { LanguageMenu } from './LanguageMenu.tsx'
import { Logo } from './Logo.tsx'
import { UserSection } from './UserSection.tsx'

interface TopBarProps {
  user: User | null
}

export function TopBar({ user }: TopBarProps) {
  const loggedInStyle = { bgcolor: 'background.paper', borderBottom: 1, borderColor: 'divider' }

  return (
    <AppBar position="static" color="transparent" elevation={0} sx={user ? loggedInStyle : undefined}>
      <Container maxWidth="lg">
        <Toolbar disableGutters sx={{ justifyContent: 'space-between', minHeight: 72 }}>
          <Logo />
          <Stack direction="row" spacing={0.5} sx={{ alignItems: 'center' }}>
            <LanguageMenu />
            <ColorModeButton />
            {user && <UserSection user={user} />}
          </Stack>
        </Toolbar>
      </Container>
    </AppBar>
  )
}
