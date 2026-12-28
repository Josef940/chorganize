import Box from '@mui/material/Box'
import Stack from '@mui/material/Stack'
import Typography from '@mui/material/Typography'
import logo from './logo.svg'

export function Logo() {
  return (
    <Stack direction="row" spacing={1.25} sx={{ alignItems: 'center' }}>
      {/* The name is right next to it, so screen readers don't need a description of the picture. */}
      <Box component="img" src={logo} alt="" sx={{ width: 36, height: 36 }} />
      <Typography sx={{ fontWeight: 700, fontSize: 19, letterSpacing: '-0.02em' }}>Chorganize</Typography>
    </Stack>
  )
}
