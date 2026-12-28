export default {
  // The BFF rejects API calls without this header, see CsrfHeaderCheck.
  onBeforeRequest: ({ requestBuilder }) => {
    requestBuilder.headers.set('X-Csrf', '1')
  },
}
