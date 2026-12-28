import Pagination from '@mui/material/Pagination'
import { useTranslation } from 'react-i18next'

interface PageNavigationProps {
  page: number
  pageCount: number
  onPageChange: (page: number) => void
}

export function PageNavigation({ page, pageCount, onPageChange }: PageNavigationProps) {
  const { t } = useTranslation()

  function getLabel(type: string, itemPage: number | null, isSelected: boolean) {
    if (type === 'previous') {
      return t('pages.previous')
    }
    if (type === 'next') {
      return t('pages.next')
    }
    return isSelected ? t('pages.current', { page: itemPage }) : t('pages.goTo', { page: itemPage })
  }

  return (
    <Pagination
      page={page}
      count={pageCount}
      // Shows fewer page numbers at a time, so they fit on one line on a phone.
      siblingCount={0}
      color="primary"
      aria-label={t('pages.label')}
      getItemAriaLabel={getLabel}
      onChange={(_, newPage) => onPageChange(newPage)}
      sx={{ display: 'flex', justifyContent: 'center', marginTop: 4 }}
    />
  )
}
