import { useCallback, useEffect, useState } from 'react'

interface Result<T> {
  load: () => Promise<T>
  data?: T
  error?: string
}

// Runs an API call on mount and whenever `load` changes, so wrap it in useCallback.
export function useLoad<T>(load: () => Promise<T>) {
  const [result, setResult] = useState<Result<T>>()
  const [version, setVersion] = useState(0)

  useEffect(() => {
    // A slow response for a previous request must not overwrite a newer one.
    let ignore = false
    load().then(
      (data) => !ignore && setResult({ load, data }),
      (error: Error) => !ignore && setResult({ load, error: error.message }),
    )
    return () => {
      ignore = true
    }
  }, [load, version])

  const reload = useCallback(() => setVersion((v) => v + 1), [])
  const current = result?.load === load ? result : undefined

  return { data: current?.data, error: current?.error, reload }
}
