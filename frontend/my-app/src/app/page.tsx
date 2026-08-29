"use client";

import { Suspense } from "react";
import LoginClient from "./loginClient";

function LoginPageLoading() {
  return (
    <div className="min-h-screen bg-white">
      <div className="mx-auto flex min-h-screen w-full max-w-7xl items-center justify-center px-4 py-8 sm:px-6 lg:px-8">
        <div className="grid w-full max-w-5xl overflow-hidden rounded-3xl border border-slate-200 bg-white shadow-xl lg:grid-cols-2">
          <div className="hidden flex-col justify-center bg-gray-200 px-10 py-12 lg:flex">
            <div className="mb-6 h-28 w-28 animate-pulse rounded-2xl bg-slate-300" />

            <div className="space-y-3">
              <div className="h-8 w-60 animate-pulse rounded-lg bg-slate-300" />
              <div className="h-8 w-48 animate-pulse rounded-lg bg-slate-300" />
            </div>

            <div className="mt-6 space-y-3">
              <div className="h-4 w-full max-w-md animate-pulse rounded bg-slate-300" />
              <div className="h-4 w-11/12 animate-pulse rounded bg-slate-300" />
              <div className="h-4 w-8/12 animate-pulse rounded bg-slate-300" />
            </div>
          </div>

          <div className="flex items-center justify-center px-5 py-8 sm:px-8 sm:py-10">
            <div className="w-full max-w-md">
              <div className="mb-8 flex flex-col items-center text-center lg:hidden">
                <div className="mb-4 h-24 w-24 animate-pulse rounded-2xl bg-slate-200" />
                <div className="h-7 w-72 max-w-full animate-pulse rounded-lg bg-slate-200" />
                <div className="mt-3 h-4 w-56 animate-pulse rounded bg-slate-200" />
              </div>

              <div className="mb-6 hidden lg:block">
                <div className="h-8 w-24 animate-pulse rounded-lg bg-slate-200" />
                <div className="mt-3 h-4 w-72 animate-pulse rounded bg-slate-200" />
              </div>

              <div className="space-y-4">
                <div>
                  <div className="mb-2 h-4 w-16 animate-pulse rounded bg-slate-200" />
                  <div className="h-12 w-full animate-pulse rounded-xl bg-slate-200" />
                </div>

                <div>
                  <div className="mb-2 h-4 w-16 animate-pulse rounded bg-slate-200" />
                  <div className="h-12 w-full animate-pulse rounded-xl bg-slate-200" />
                </div>
              </div>

              <div className="mt-6 space-y-3">
                <div className="h-12 w-full animate-pulse rounded-xl bg-blue-200" />
                <div className="h-12 w-full animate-pulse rounded-xl bg-blue-100" />
                <div className="h-12 w-full animate-pulse rounded-xl bg-slate-200" />
              </div>
            </div>
          </div>
        </div>
      </div>

      <div className="fixed bottom-5 right-5 z-50">
        <div className="h-14 w-14 animate-pulse rounded-full bg-blue-200 shadow-lg" />
      </div>
    </div>
  );
}

export default function Home() {
  return (
    <Suspense fallback={<LoginPageLoading />}>
      <LoginClient />
    </Suspense>
  );
}
