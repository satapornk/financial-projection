import { useState } from 'react';
import { copyToYear } from '../api/lineItems';

interface Props {
  fromYear: number;
  toYear: number;
  onSuccess: () => void;
  onClose: () => void;
}

type Step = 'confirm' | 'conflict' | 'done' | 'error';

export function CopyToNextYearDialog({ fromYear, toYear, onSuccess, onClose }: Props) {
  const [step, setStep]       = useState<Step>('confirm');
  const [loading, setLoading] = useState(false);
  const [conflictMsg, setConflictMsg] = useState('');
  const [errorMsg, setErrorMsg]       = useState('');

  async function handleCopy(mode?: 'replace' | 'merge') {
    setLoading(true);
    try {
      const result = await copyToYear(fromYear, toYear, mode);

      if (result.hasConflicts && !mode) {
        setConflictMsg(result.message ?? `ปี ${toYear} มีรายการอยู่แล้ว`);
        setStep('conflict');
      } else {
        setStep('done');
        onSuccess();
      }
    } catch {
      setErrorMsg('เกิดข้อผิดพลาด กรุณาลองอีกครั้ง');
      setStep('error');
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="dialog-overlay" role="dialog" aria-modal="true">
      <div className="dialog-box">
        {step === 'confirm' && (
          <>
            <h2 className="dialog-title">Copy ไปปี {toYear}?</h2>
            <p className="dialog-body">
              รายการ Line Items จากปี {fromYear} จะถูก copy ไปยังปี {toYear}{' '}
              โดยไม่นำยอดเงินไปด้วย
            </p>
            <div className="dialog-actions">
              <button className="btn-secondary" onClick={onClose} disabled={loading}>
                ยกเลิก
              </button>
              <button className="btn-primary" onClick={() => handleCopy()} disabled={loading}>
                {loading ? 'กำลัง Copy...' : 'Copy'}
              </button>
            </div>
          </>
        )}

        {step === 'conflict' && (
          <>
            <h2 className="dialog-title">พบรายการในปี {toYear}</h2>
            <p className="dialog-body">{conflictMsg}</p>
            <p className="dialog-body">เลือกวิธีจัดการ:</p>
            <div className="dialog-actions column">
              <button
                className="btn-primary"
                onClick={() => handleCopy('merge')}
                disabled={loading}
              >
                Merge — เพิ่มเฉพาะรายการที่ยังไม่มีในปี {toYear}
              </button>
              <button
                className="btn-danger"
                onClick={() => handleCopy('replace')}
                disabled={loading}
              >
                Replace — ลบรายการเดิมทั้งหมดแล้ว copy ใหม่
              </button>
              <button className="btn-secondary" onClick={onClose} disabled={loading}>
                ยกเลิก
              </button>
            </div>
          </>
        )}

        {step === 'done' && (
          <>
            <h2 className="dialog-title">Copy สำเร็จ</h2>
            <p className="dialog-body">รายการถูก copy ไปยังปี {toYear} เรียบร้อยแล้ว</p>
            <div className="dialog-actions">
              <button className="btn-primary" onClick={onClose}>
                ตกลง
              </button>
            </div>
          </>
        )}

        {step === 'error' && (
          <>
            <h2 className="dialog-title">เกิดข้อผิดพลาด</h2>
            <p className="dialog-body error">{errorMsg}</p>
            <div className="dialog-actions">
              <button className="btn-secondary" onClick={onClose}>
                ปิด
              </button>
            </div>
          </>
        )}
      </div>
    </div>
  );
}
