import type { ReactNode } from "react";
import { Guard } from "@/components/Guard";

export default function AdminLayout({ children }: { children: ReactNode }) {
  return <Guard perfil="Admin">{children}</Guard>;
}
