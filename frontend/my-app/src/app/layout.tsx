import type { Metadata } from "next";
import "./globals.css";
import { UserProvider } from "@/context/userContext";
import { ReactQueryProvider } from "@/providers/reactQueryProvider";
import ToastProvider from "@/providers/toastProvider";
import { APP_DESCRIPTION, APP_NAME } from "@/config/app";

export const metadata: Metadata = {
  title: APP_NAME,
  description: APP_DESCRIPTION,
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="pt-BR">
      <body>
        <ReactQueryProvider>
          <UserProvider>{children}</UserProvider>
          <ToastProvider />
        </ReactQueryProvider>
      </body>
    </html>
  );
}
